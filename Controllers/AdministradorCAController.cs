using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub.ViewModel;

namespace Projeto_MusicHub.Controllers;

[Authorize(Roles = "Administrador")]
public class AdministradorCAController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public AdministradorCAController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    private async Task CarregarArtistas()
    {
        ViewBag.Artistas = await _context.Artistas
            .OrderBy(c => c.NomeAutor)
            .ToListAsync();
    }

    private static bool ExtensaoImagemValida(string fileName)
    {
        var extensao = Path.GetExtension(fileName).ToLowerInvariant();
        string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };
        return extensoesPermitidas.Contains(extensao);
    }

    // =====================================================================
    // LISTAR (GET: /AdministradorCA)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Index(string? busca)
    {
        var query = _context.Artistas
            .AsNoTracking()
            .Include(a => a.IdMusica)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(a =>
                a.NomeAutor.Contains(busca) ||
                (a.Genero != null && a.Genero.Contains(busca)) ||
                (a.Descricao != null && a.Descricao.Contains(busca)));
        }

        var artistas = await query
            .OrderByDescending(a => a.IdArtista)
            .Select(a => new ArtistaListaViewModel
            {
                IdArtista = a.IdArtista,
                NomeAutor = a.NomeAutor,
                CaminhoImagem = a.CaminhoImagem,
                Genero = a.Genero,
                Descricao = a.Descricao,
                QuantidadeMusicas = a.IdMusica.Count(m => m.Excluido != true)
            })
            .ToListAsync();

        ViewBag.Busca = busca;
        return View(artistas);
    }

    // =====================================================================
    // CADASTRAR (GET: /AdministradorCA/CadastrarArtistas)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> CadastrarArtistas()
    {
        await CarregarArtistas();
        return View(new CadastrarArtistaViewModel());
    }

    // =====================================================================
    // CADASTRAR (POST: /AdministradorCA/Cadastrar)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarArtistaViewModel model)
    {
        if (model.Foto is { Length: > 0 } && !ExtensaoImagemValida(model.Foto.FileName))
        {
            ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarArtistas();
            return View(nameof(CadastrarArtistas), model);
        }

        string? caminhoImagemSalva = null;

        try
        {
            Artistas artista = new Artistas
            {
                NomeAutor = model.NomeAutor!,
                Descricao = model.Descricao,
                Genero = model.Genero
            };

            if (model.Foto is { Length: > 0 })
            {
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;
                var caminho = Path.Combine(pasta, nomeArquivo);

                await using var stream = new FileStream(caminho, FileMode.Create);
                await model.Foto.CopyToAsync(stream);

                caminhoImagemSalva = "/imgs/usuarios/" + nomeArquivo;
                artista.CaminhoImagem = caminhoImagemSalva;
            }

            _context.Artistas.Add(artista);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Artista cadastrado com sucesso";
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

            ModelState.AddModelError(string.Empty, "Erro ao salvar o artista. Tente novamente.");
            await CarregarArtistas();
            return View(nameof(CadastrarArtistas), model);
        }
    }

    // =====================================================================
    // EDITAR (GET: /AdministradorCA/Editar/5)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var artista = await _context.Artistas
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
            return NotFound();

        var vm = new EditarArtistaViewModel
        {
            IdArtista = artista.IdArtista,
            NomeAutor = artista.NomeAutor,
            CaminhoImagemAtual = artista.CaminhoImagem,
            Genero = artista.Genero ?? string.Empty,
            Descricao = artista.Descricao ?? string.Empty
        };

        return View(vm);
    }

    // =====================================================================
    // EDITAR (POST: /AdministradorCA/Editar)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(EditarArtistaViewModel model)
    {
        var artista = await _context.Artistas
            .FirstOrDefaultAsync(a => a.IdArtista == model.IdArtista);

        if (artista == null)
            return NotFound();

        if (model.Foto is { Length: > 0 } && !ExtensaoImagemValida(model.Foto.FileName))
        {
            ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? novaImagemSalva = null;

        try
        {
            artista.NomeAutor = model.NomeAutor;
            artista.Genero = model.Genero;
            artista.Descricao = model.Descricao;

            if (model.Foto is { Length: > 0 })
            {
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();
                var nomeArquivo = Guid.NewGuid().ToString() + extensao;
                var caminho = Path.Combine(pasta, nomeArquivo);

                await using var stream = new FileStream(caminho, FileMode.Create);
                await model.Foto.CopyToAsync(stream);

                novaImagemSalva = "/imgs/usuarios/" + nomeArquivo;

                if (!string.IsNullOrWhiteSpace(artista.CaminhoImagem) && artista.CaminhoImagem.StartsWith("/"))
                {
                    var caminhoAntigo = Path.Combine(_environment.WebRootPath, artista.CaminhoImagem.TrimStart('/'));
                    if (System.IO.File.Exists(caminhoAntigo))
                        System.IO.File.Delete(caminhoAntigo);
                }

                artista.CaminhoImagem = novaImagemSalva;
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Artista atualizado com sucesso";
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

            ModelState.AddModelError(string.Empty, "Erro ao atualizar o artista. Tente novamente.");
            return View(model);
        }
    }

    // =====================================================================
    // EXCLUIR (POST: /AdministradorCA/Excluir/5)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var artista = await _context.Artistas
            .Include(a => a.IdMusica)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista != null)
        {
            // Impede excluir artista que ainda possui músicas ativas vinculadas
            if (artista.IdMusica.Any(m => m.Excluido != true))
            {
                TempData["Erro"] = "Não é possível excluir um artista que possui músicas ativas vinculadas.";
                return RedirectToAction(nameof(Index));
            }

            artista.IdMusica.Clear();

            var feats = await _context.Feat
                .Where(f => f.IdArtista == id)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(artista.CaminhoImagem) && artista.CaminhoImagem.StartsWith("/"))
            {
                var caminhoFoto = Path.Combine(_environment.WebRootPath, artista.CaminhoImagem.TrimStart('/'));
                if (System.IO.File.Exists(caminhoFoto))
                    System.IO.File.Delete(caminhoFoto);
            }

            _context.Artistas.Remove(artista);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Artista excluído com sucesso";
        }

        return RedirectToAction(nameof(Index));
    }
}