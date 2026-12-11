
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHub.Data;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub_MVC.ViewModels;
using Projeto_MusicHub.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Projeto_MusicHub.ViewModels;
using Microsoft.AspNetCore.Authorization;


namespace Projeto_MusicHub_MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class MusicasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MusicasController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // =====================================================================
        // LISTAR (GET: /Musicas)
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Index(string? busca)
        {
            var query = _context.Musicas
                .AsNoTracking()
                .Include(m => m.IdArtista)
                .Include(m => m.IdAlbuns)
                .Where(m => m.Excluido != true);

            if (!string.IsNullOrWhiteSpace(busca))
            {
                query = query.Where(m =>
                    m.NomeMusica.Contains(busca) ||
                    (m.Genero != null && m.Genero.Contains(busca)) ||
                    m.IdArtista.Any(a => a.NomeAutor.Contains(busca)) ||
                    m.IdAlbuns.Any(al => al.Nome.Contains(busca)));
            }

            var musicas = await query
                .OrderByDescending(m => m.IdMusica)
                .Select(m => new MusicaListaViewModel
                {
                    IdMusica = m.IdMusica,
                    NomeMusica = m.NomeMusica,
                    ArtistaPrincipal = m.IdArtista.Select(a => a.NomeAutor).FirstOrDefault() ?? "Sem artista",
                    Album = m.IdAlbuns.Select(al => al.Nome).FirstOrDefault() ?? "Single",
                    Genero = m.Genero,
                    DataLancamento = m.DataLancamento,
                    ConteudoExplicito = m.ConteudoExplicito ?? false,
                    CaminhoAudio = m.CaminhoAudio
                })
                .ToListAsync();

            ViewBag.Busca = busca;
            return View(musicas);
        }

        // =====================================================================
        // CRIAR (GET: /Musicas/Criar)
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Criar()
        {
            var vm = new AdicionarMusicaViewModel();
            await CarregarListasCriacaoAsync(vm);
            return View(vm);
        }

        // =====================================================================
        // CRIAR (POST: /Musicas/Criar)
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(AdicionarMusicaViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await CarregarListasCriacaoAsync(vm);
                return View(vm);
            }

            // 1. Salvar o arquivo de áudio em wwwroot/audio/musicas
            string? caminhoAudio = null;
            if (vm.ArquivoAudio is { Length: > 0 })
            {
                var pastaAudio = Path.Combine(_env.WebRootPath, "audio", "musicas");
                Directory.CreateDirectory(pastaAudio);

                var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(vm.ArquivoAudio.FileName)}";
                var caminhoCompleto = Path.Combine(pastaAudio, nomeArquivo);

                await using var stream = new FileStream(caminhoCompleto, FileMode.Create);
                await vm.ArquivoAudio.CopyToAsync(stream);

                caminhoAudio = $"/audio/musicas/{nomeArquivo}";
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 2. Gerar próximo IdMusica (coluna sem IDENTITY no banco)
                int proximoIdMusica = (await _context.Musicas.MaxAsync(m => (int?)m.IdMusica) ?? 0) + 1;

                // 3. Garantir um IdFeat válido (coluna NOT NULL em Musicas)
                var feat = await _context.Feat
                    .FirstOrDefaultAsync(f => f.IdArtista == vm.IdArtistaPrincipal);

                if (feat == null)
                {
                    int proximoIdFeat = (await _context.Feat.MaxAsync(f => (int?)f.IdFeat) ?? 0) + 1;
                    feat = new Feat
                    {
                        IdFeat = proximoIdFeat,
                        IdArtista = vm.IdArtistaPrincipal
                    };
                    _context.Feat.Add(feat);
                    await _context.SaveChangesAsync();
                }

                // 4. Criar a entidade Musicas
                var musica = new Musicas
                {
                    IdMusica = proximoIdMusica,
                    NomeMusica = vm.NomeMusica,
                    Genero = vm.Genero,
                    Produtora = vm.Produtora,
                    Compositor = vm.Compositor,
                    DataLancamento = vm.DataLancamento.HasValue
                        ? DateOnly.FromDateTime(vm.DataLancamento.Value)
                        : null,
                    CaminhoAudio = caminhoAudio,
                    Gravadora = vm.Gravadora,
                    ConteudoExplicito = vm.ConteudoExplicito,
                    Excluido = false,
                    IdFeat = feat.IdFeat
                };

                // 5. Vincular Artista Principal (Musicas_Artistas)
                var artistaPrincipal = await _context.Artistas.FindAsync(vm.IdArtistaPrincipal);
                if (artistaPrincipal != null)
                {
                    musica.IdArtista.Add(artistaPrincipal);
                }

                // 6. Vincular Álbum, se selecionado (Albuns_Musicas)
                if (vm.IdAlbum.HasValue)
                {
                    var album = await _context.Albuns.FindAsync(vm.IdAlbum.Value);
                    if (album != null)
                    {
                        musica.IdAlbuns.Add(album);
                    }
                }

                _context.Musicas.Add(musica);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Erro ao salvar a música. Tente novamente.");
                await CarregarListasCriacaoAsync(vm);
                return View(vm);
            }
        }

        // =====================================================================
        // EDITAR (GET: /Musicas/Editar/5)
        // =====================================================================
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var musica = await _context.Musicas
                .Include(m => m.IdArtista)
                .Include(m => m.IdAlbuns)
                .FirstOrDefaultAsync(m => m.IdMusica == id && m.Excluido != true);

            if (musica == null)
            {
                return NotFound();
            }

            var vm = new EditarMusicaViewModel
            {
                IdMusica = musica.IdMusica,
                NomeMusica = musica.NomeMusica,
                Genero = musica.Genero,
                Produtora = musica.Produtora,
                Compositor = musica.Compositor,
                Gravadora = musica.Gravadora,
                DataLancamento = musica.DataLancamento.HasValue
                    ? musica.DataLancamento.Value.ToDateTime(TimeOnly.MinValue)
                    : null,
                ConteudoExplicito = musica.ConteudoExplicito ?? false,
                CaminhoAudioAtual = musica.CaminhoAudio,
                IdArtistaPrincipal = musica.IdArtista.FirstOrDefault()?.IdArtista ?? 0,
                IdAlbum = musica.IdAlbuns.FirstOrDefault()?.IdAlbuns
            };

            await CarregarListasEdicaoAsync(vm);
            return View(vm);
        }

        // =====================================================================
        // EDITAR (POST: /Musicas/Editar)
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarMusicaViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await CarregarListasEdicaoAsync(vm);
                return View(vm);
            }

            var musica = await _context.Musicas
                .Include(m => m.IdArtista)
                .Include(m => m.IdAlbuns)
                .FirstOrDefaultAsync(m => m.IdMusica == vm.IdMusica);

            if (musica == null)
            {
                return NotFound();
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Se enviou um novo áudio, salva o novo e remove o antigo
                if (vm.ArquivoAudio is { Length: > 0 })
                {
                    var pastaAudio = Path.Combine(_env.WebRootPath, "audio", "musicas");
                    Directory.CreateDirectory(pastaAudio);

                    var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(vm.ArquivoAudio.FileName)}";
                    var caminhoCompleto = Path.Combine(pastaAudio, nomeArquivo);

                    await using var stream = new FileStream(caminhoCompleto, FileMode.Create);
                    await vm.ArquivoAudio.CopyToAsync(stream);

                    if (!string.IsNullOrWhiteSpace(musica.CaminhoAudio))
                    {
                        var caminhoAntigo = Path.Combine(_env.WebRootPath, musica.CaminhoAudio.TrimStart('/'));
                        if (System.IO.File.Exists(caminhoAntigo))
                        {
                            System.IO.File.Delete(caminhoAntigo);
                        }
                    }

                    musica.CaminhoAudio = $"/audio/musicas/{nomeArquivo}";
                }

                // 2. Atualizar campos da tabela Musicas
                musica.NomeMusica = vm.NomeMusica;
                musica.Genero = vm.Genero;
                musica.Produtora = vm.Produtora;
                musica.Compositor = vm.Compositor;
                musica.Gravadora = vm.Gravadora;
                musica.ConteudoExplicito = vm.ConteudoExplicito;
                musica.DataLancamento = vm.DataLancamento.HasValue
                    ? DateOnly.FromDateTime(vm.DataLancamento.Value)
                    : null;

                // 3. Atualizar Artista Principal (Musicas_Artistas)
                musica.IdArtista.Clear();
                var artistaPrincipal = await _context.Artistas.FindAsync(vm.IdArtistaPrincipal);
                if (artistaPrincipal != null)
                {
                    musica.IdArtista.Add(artistaPrincipal);
                }

                // 4. Atualizar Álbum (Albuns_Musicas)
                musica.IdAlbuns.Clear();
                if (vm.IdAlbum.HasValue)
                {
                    var album = await _context.Albuns.FindAsync(vm.IdAlbum.Value);
                    if (album != null)
                    {
                        musica.IdAlbuns.Add(album);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Erro ao atualizar a música. Tente novamente.");
                await CarregarListasEdicaoAsync(vm);
                return View(vm);
            }
        }

        // =====================================================================
        // EXCLUIR (POST: /Musicas/Excluir/5)
        // =====================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var musica = await _context.Musicas.FindAsync(id);
            if (musica != null)
            {
                musica.Excluido = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // MÉTODOS AUXILIARES PARA DROPDOWNS
        // =====================================================================
        private async Task CarregarListasCriacaoAsync(AdicionarMusicaViewModel vm)
        {
            ViewBag.ListaArtistas = await _context.Artistas
                .OrderBy(a => a.NomeAutor)
                .ToListAsync();

            ViewBag.ListaAlbuns = await _context.Albuns
                .OrderBy(a => a.Nome)
                .ToListAsync();

            vm.Artistas = await _context.Artistas
                .OrderBy(a => a.NomeAutor)
                .Select(a => new SelectListItem
                {
                    Value = a.IdArtista.ToString(),
                    Text = a.NomeAutor
                })
                .ToListAsync();

            vm.Albuns = await _context.Albuns
                .OrderBy(a => a.Nome)
                .Select(a => new SelectListItem
                {
                    Value = a.IdAlbuns.ToString(),
                    Text = a.Nome
                })
                .ToListAsync();
        }

        private async Task CarregarListasEdicaoAsync(EditarMusicaViewModel vm)
        {
            vm.Artistas = await _context.Artistas
                .OrderBy(a => a.NomeAutor)
                .Select(a => new SelectListItem
                {
                    Value = a.IdArtista.ToString(),
                    Text = a.NomeAutor
                })
                .ToListAsync();

            vm.Albuns = await _context.Albuns
                .OrderBy(a => a.Nome)
                .Select(a => new SelectListItem
                {
                    Value = a.IdAlbuns.ToString(),
                    Text = a.Nome
                })
                .ToListAsync();
        }
    }
}