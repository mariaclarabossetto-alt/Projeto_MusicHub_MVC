using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub.ViewModels;

namespace Projeto_MusicHub.Controllers;

public class HomeController : Controller
{

    private readonly AppDbContext _context;



    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {


        List<MidiaViewModel> albumList = new();

        foreach (Albuns a in _context.Albuns.ToList())
        {

            List<Artistas> artistas = _context.Artistas.Where(r => r.IdMusica == a.IdMusica).ToList();
            List<string> nomesArtistas = new();

            foreach (Artistas ar in artistas)
            {
                nomesArtistas.Add(ar.NomeAutor);
            }
            var model = new MidiaViewModel
            {
                Tipo = "Album",
                Id = a.IdAlbuns,
                Nome = a.Nome,
                Autor = nomesArtistas
            };
            albumList.Add(model);
        }

        return View(albumList);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
