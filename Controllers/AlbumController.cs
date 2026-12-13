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
            .Include(m => m.IdArtista)
            .OrderBy(m => m.NomeMusica)
            .ToListAsync();
    }

    private async Task CarregarArtistas()
    {
        ViewBag.Musicas = await _context.Artistas
            .OrderBy(u => u.NomeAutor)
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? busca)
    {
        var consulta = _context.Albuns.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
            consulta = consulta.Where(a => a.Nome.Contains(busca) || (a.Genero != null && a.Genero.Contains(busca)));
        ViewBag.Busca = busca;
        return View(await consulta.Include(a => a.IdMusica).OrderBy(a => a.Nome).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Adicionar()
    {
        await CarregarArtistasEMusicas();
        ViewBag.Albuns = await _context.Albuns.OrderBy(a => a.Nome).ToListAsync();
        return View(new AdicionarAlbumViewModel());
    }


    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var album = await _context.Albuns.Include(a => a.IdMusica).ThenInclude(m => m.IdArtista).FirstOrDefaultAsync(a => a.IdAlbuns == id);
        if (album == null) return NotFound();
        await CarregarArtistasEMusicas();
        ViewBag.Albuns = await _context.Albuns.OrderBy(a => a.Nome).ToListAsync();
        var artistasIds = album.IdMusica.SelectMany(m => m.IdArtista).Select(a => a.IdArtista).Distinct().ToList();
        return View("Adicionar", new AdicionarAlbumViewModel {
            IdAlbuns = album.IdAlbuns, Nome = album.Nome, Genero = album.Genero,
            IdMusicas = album.IdMusica.Select(m => m.IdMusica).ToList(), IdArtistas = artistasIds
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(AdicionarAlbumViewModel model)
    {
        if (model.IdArtistas.Count == 0)
            ModelState.AddModelError(nameof(model.IdArtistas), "Selecione pelo menos um artista.");

        var idsArtistas = model.IdArtistas.Distinct().ToList();
        var idsMusicas = model.IdMusicas.Distinct().ToList();

        // Confere se todos os artistas selecionados existem no banco.
        var artistas = await _context.Artistas
            .Where(a => idsArtistas.Contains(a.IdArtista))
            .ToListAsync();

        if (artistas.Count != idsArtistas.Count)
            ModelState.AddModelError(nameof(model.IdArtistas), "Selecione apenas artistas cadastrados.");

        // Confere se as músicas existem e pertencem a algum dos artistas selecionados.
        var musicas = await _context.Musicas
            .Include(m => m.IdArtista)
            .Where(m => idsMusicas.Contains(m.IdMusica))
            .ToListAsync();

        if (musicas.Count != idsMusicas.Count ||
            musicas.Any(m => !m.IdArtista.Any(a => idsArtistas.Contains(a.IdArtista))))
        {
            ModelState.AddModelError(nameof(model.IdMusicas),
                "Selecione somente músicas que pertençam ao(s) artista(s) escolhido(s).");
        }

        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
                ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarArtistasEMusicas();
            ViewBag.Albuns = await _context.Albuns.OrderBy(a => a.Nome).ToListAsync();
            return View(nameof(Adicionar), model);
        }

        Albuns albuns;
        if (model.IdAlbuns > 0)
        {
            albuns = await _context.Albuns.Include(a => a.IdMusica).FirstOrDefaultAsync(a => a.IdAlbuns == model.IdAlbuns);
            if (albuns == null) return NotFound();
            albuns.IdMusica.Clear();
        }
        else
        {
            albuns = new Albuns { DataCriacao = DateOnly.FromDateTime(DateTime.Now) };
            _context.Albuns.Add(albuns);
        }
        albuns.Nome = model.Nome;
        albuns.Genero = model.Genero;

        if (model.Foto != null)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "img", "albuns");
            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            var nomeArquivo = Guid.NewGuid().ToString() + extensao;
            var caminho = Path.Combine(pasta, nomeArquivo);

            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                await model.Foto.CopyToAsync(stream);
            }

            albuns.CaminhoImagem = "/img/albuns/" + nomeArquivo;
        }

        foreach (var musica in musicas)
            albuns.IdMusica.Add(musica);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = model.IdAlbuns > 0 ? "Álbum atualizado com sucesso" : "Álbum cadastrado com sucesso";
        return RedirectToAction(nameof(Adicionar));
    }
}
