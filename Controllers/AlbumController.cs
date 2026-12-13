using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC;

[Authorize(Roles = "Administrador")]
public class AlbumController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public AlbumController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    private async Task CarregarArtistasEMusicas()
    {
        ViewBag.Artistas = await _context.Artistas
            .OrderBy(a => a.NomeAutor)
            .ToListAsync();

        ViewBag.Musicas = await _context.Musicas
            .Where(m => m.Excluido != true)
            .Include(m => m.IdArtista)
            .OrderBy(m => m.NomeMusica)
            .ToListAsync();
    }

    private static bool ExtensaoImagemValida(string fileName)
    {
        var extensao = Path.GetExtension(fileName).ToLowerInvariant();
        string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };
        return extensoesPermitidas.Contains(extensao);
    }

    // =====================================================================
    // LISTAR (GET: /Album)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Index(string? busca)
    {
        var query = _context.Albuns
            .AsNoTracking()
            .Include(al => al.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(al =>
                al.Nome.Contains(busca) ||
                (al.Genero != null && al.Genero.Contains(busca)) ||
                al.IdMusica.Any(m => m.Excluido != true && m.IdArtista.Any(a => a.NomeAutor.Contains(busca))));
        }

        var albuns = await query
            .OrderByDescending(al => al.IdAlbuns)
            .Select(al => new AlbumListaViewModel
            {
                IdAlbuns = al.IdAlbuns,
                Nome = al.Nome,
                CaminhoImagem = al.CaminhoImagem,
                ArtistaPrincipal = al.IdMusica
                    .Where(m => m.Excluido != true)
                    .SelectMany(m => m.IdArtista)
                    .Select(a => a.NomeAutor)
                    .FirstOrDefault() ?? "Sem artista",
                Genero = al.Genero,
                DataCriacao = al.DataCriacao,
                QuantidadeMusicas = al.IdMusica.Count(m => m.Excluido != true)
            })
            .ToListAsync();

        ViewBag.Busca = busca;
        return View(albuns);
    }

    // =====================================================================
    // ADICIONAR (GET: /Album/Adicionar)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Adicionar()
    {
        await CarregarArtistasEMusicas();
        return View(new AdicionarAlbumViewModel());
    }

    // =====================================================================
    // ADICIONAR (POST: /Album/Adicionar)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(AdicionarAlbumViewModel model)
    {
        if (model.IdArtistas.Count == 0)
            ModelState.AddModelError(nameof(model.IdArtistas), "Selecione pelo menos um artista.");

        var idsArtistas = model.IdArtistas.Distinct().ToList();
        var idsMusicas = model.IdMusicas.Distinct().ToList();

        var artistas = await _context.Artistas
            .Where(a => idsArtistas.Contains(a.IdArtista))
            .ToListAsync();

        if (artistas.Count != idsArtistas.Count)
            ModelState.AddModelError(nameof(model.IdArtistas), "Selecione apenas artistas cadastrados.");

        var musicas = await _context.Musicas
            .Include(m => m.IdArtista)
            .Where(m => idsMusicas.Contains(m.IdMusica) && m.Excluido != true)
            .ToListAsync();

        if (musicas.Count != idsMusicas.Count ||
            musicas.Any(m => !m.IdArtista.Any(a => idsArtistas.Contains(a.IdArtista))))
        {
            ModelState.AddModelError(nameof(model.IdMusicas),
                "Selecione somente músicas que pertençam ao(s) artista(s) escolhido(s).");
        }

        if (model.Foto is { Length: > 0 } && !ExtensaoImagemValida(model.Foto.FileName))
        {
            ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarArtistasEMusicas();
            return View(nameof(Adicionar), model);
        }

        string? caminhoImagemSalva = null;

        try
        {
            Albuns albuns = new Albuns
            {
                Nome = model.Nome,
                Genero = model.Genero,
                DataCriacao = DateOnly.FromDateTime(DateTime.Now)
            };

            if (model.Foto is { Length: > 0 })
            {
                var pasta = Path.Combine(_environment.WebRootPath, "img", "albuns");
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;
                var caminho = Path.Combine(pasta, nomeArquivo);

                await using var stream = new FileStream(caminho, FileMode.Create);
                await model.Foto.CopyToAsync(stream);

                caminhoImagemSalva = "/img/albuns/" + nomeArquivo;
                albuns.CaminhoImagem = caminhoImagemSalva;
            }

            foreach (var musica in musicas)
                albuns.IdMusica.Add(musica);

            _context.Albuns.Add(albuns);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Álbum cadastrado com sucesso";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            if (!string.IsNullOrWhiteSpace(caminhoImagemSalva))
            {
                var arquivoOrfao = Path.Combine(_environment.WebRootPath, caminhoImagemSalva.TrimStart('/'));
                if (System.IO.File.Exists(arquivoOrfao))
                    System.IO.File.Delete(arquivoOrfao);
            }

            ModelState.AddModelError(string.Empty, "Erro ao salvar o álbum. Tente novamente.");
            await CarregarArtistasEMusicas();
            return View(nameof(Adicionar), model);
        }
    }

    // =====================================================================
    // EDITAR (GET: /Album/Editar/5)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var album = await _context.Albuns
            .Include(al => al.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .FirstOrDefaultAsync(al => al.IdAlbuns == id);

        if (album == null)
            return NotFound();

        var vm = new EditarAlbumViewModel
        {
            IdAlbuns = album.IdAlbuns,
            Nome = album.Nome,
            Genero = album.Genero,
            CaminhoImagemAtual = album.CaminhoImagem,
            IdArtistas = album.IdMusica
                .Where(m => m.Excluido != true)
                .SelectMany(m => m.IdArtista)
                .Select(a => a.IdArtista)
                .Distinct()
                .ToList(),
            IdMusicas = album.IdMusica
                .Where(m => m.Excluido != true)
                .Select(m => m.IdMusica)
                .ToList()
        };

        await CarregarArtistasEMusicas();
        return View(vm);
    }

    // =====================================================================
    // EDITAR (POST: /Album/Editar)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(EditarAlbumViewModel model)
    {
        var album = await _context.Albuns
            .Include(al => al.IdMusica)
            .FirstOrDefaultAsync(al => al.IdAlbuns == model.IdAlbuns);

        if (album == null)
            return NotFound();

        if (model.IdArtistas.Count == 0)
            ModelState.AddModelError(nameof(model.IdArtistas), "Selecione pelo menos um artista.");

        var idsArtistas = model.IdArtistas.Distinct().ToList();
        var idsMusicas = model.IdMusicas.Distinct().ToList();

        var artistas = await _context.Artistas
            .Where(a => idsArtistas.Contains(a.IdArtista))
            .ToListAsync();

        if (artistas.Count != idsArtistas.Count)
            ModelState.AddModelError(nameof(model.IdArtistas), "Selecione apenas artistas cadastrados.");

        var musicas = await _context.Musicas
            .Include(m => m.IdArtista)
            .Where(m => idsMusicas.Contains(m.IdMusica) && m.Excluido != true)
            .ToListAsync();

        if (musicas.Count != idsMusicas.Count ||
            musicas.Any(m => !m.IdArtista.Any(a => idsArtistas.Contains(a.IdArtista))))
        {
            ModelState.AddModelError(nameof(model.IdMusicas),
                "Selecione somente músicas que pertençam ao(s) artista(s) escolhido(s).");
        }

        if (model.Foto is { Length: > 0 } && !ExtensaoImagemValida(model.Foto.FileName))
        {
            ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarArtistasEMusicas();
            return View(model);
        }

        string? novaImagemSalva = null;

        try
        {
            album.Nome = model.Nome;
            album.Genero = model.Genero;

            if (model.Foto is { Length: > 0 })
            {
                var pasta = Path.Combine(_environment.WebRootPath, "img", "albuns");
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;
                var caminho = Path.Combine(pasta, nomeArquivo);

                await using var stream = new FileStream(caminho, FileMode.Create);
                await model.Foto.CopyToAsync(stream);

                novaImagemSalva = "/img/albuns/" + nomeArquivo;

                if (!string.IsNullOrWhiteSpace(album.CaminhoImagem) && album.CaminhoImagem.StartsWith("/"))
                {
                    var caminhoAntigo = Path.Combine(_environment.WebRootPath, album.CaminhoImagem.TrimStart('/'));
                    if (System.IO.File.Exists(caminhoAntigo))
                        System.IO.File.Delete(caminhoAntigo);
                }

                album.CaminhoImagem = novaImagemSalva;
            }

            album.IdMusica.Clear();
            foreach (var musica in musicas)
                album.IdMusica.Add(musica);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Álbum atualizado com sucesso";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            if (!string.IsNullOrWhiteSpace(novaImagemSalva))
            {
                var arquivoOrfao = Path.Combine(_environment.WebRootPath, novaImagemSalva.TrimStart('/'));
                if (System.IO.File.Exists(arquivoOrfao))
                    System.IO.File.Delete(arquivoOrfao);
            }

            ModelState.AddModelError(string.Empty, "Erro ao atualizar o álbum. Tente novamente.");
            await CarregarArtistasEMusicas();
            return View(model);
        }
    }

    // =====================================================================
    // EXCLUIR (POST: /Album/Excluir/5)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var album = await _context.Albuns
            .Include(al => al.IdMusica)
            .FirstOrDefaultAsync(al => al.IdAlbuns == id);

        if (album != null)
        {
            album.IdMusica.Clear();

            if (!string.IsNullOrWhiteSpace(album.CaminhoImagem) && album.CaminhoImagem.StartsWith("/"))
            {
                var caminhoCapa = Path.Combine(_environment.WebRootPath, album.CaminhoImagem.TrimStart('/'));
                if (System.IO.File.Exists(caminhoCapa))
                    System.IO.File.Delete(caminhoCapa);
            }

            _context.Albuns.Remove(album);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}