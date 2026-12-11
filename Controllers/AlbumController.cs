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

    private async Task CarregarMusicas()
    {
        ViewBag.Musicas = await _context.Musicas
            .OrderBy(u => u.NomeMusica)
            .ToListAsync();
    }

    private async Task CarregarArtistas()
    {
        ViewBag.Musicas = await _context.Artistas
            .OrderBy(u => u.NomeAutor)
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Adicionar()
    {
        await CarregarArtistas();
        await CarregarMusicas();
        return View(new AdicionarAlbumViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(AdicionarAlbumViewModel model)
    {
        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
            }
        }

        if (!ModelState.IsValid)
        {
            await CarregarArtistas();
            await CarregarMusicas();
            return View(nameof(Adicionar), model);
        }

        Albuns albuns = new Albuns
        {
            Nome = model.Nome,
            Genero = model.Genero,
            DataCriacao = DateOnly.FromDateTime(DateTime.Now)
        };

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

         _context.Albuns.Add(albuns);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Álbum cadastrado com sucesso";

        return RedirectToAction(nameof(Adicionar));
    }
}