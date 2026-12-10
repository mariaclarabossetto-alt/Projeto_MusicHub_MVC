using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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

            MidiaViewModel model = new MidiaViewModel
            {
                Tipo = "Album",
                Id = a.IdAlbuns,
                Nome = a.Nome,
                Autor = GetArtists(a.IdAlbuns),
                CaminhoImagem = a.CaminhoImagem

            };
            albumList.Add(model);
        }
        ViewBag.AlbunsIndex = albumList;

        List<MidiaViewModel> artistaList = new();
        foreach (Artistas a in _context.Artistas.ToList())
        {
            MidiaViewModel model = new MidiaViewModel
            {
                Tipo = "Artista",
                Id = a.IdArtista,
                Nome = a.NomeAutor,
                Autor = null,
                CaminhoImagem = null // TROCAR APOS ATUALIZAO PQ TA FALTANDO
            };
            artistaList.Add(model);
        }
        ViewBag.ArtistasIndex = artistaList;

        List<MidiaViewModel> podcastList = new();
        foreach (Podcasts p in _context.Podcasts.ToList())
        {
            MidiaViewModel model = new MidiaViewModel
            {
                Tipo = "Podcast",
                Id = p.IdPodcast,
                Nome = p.Nome,
                CaminhoImagem = p.CaminhoImagem
            };
            podcastList.Add(model);
        }
        ViewBag.PodcastsIndex = podcastList;
        return View();
    }

    private string GetArtists(int idAlbum)
    {
        var nome = _context.Database.SqlQuery<string>($@"
        SELECT DISTINCT ar.NomeAutor AS Value
        FROM Albuns_Musicas am
        JOIN Musicas_Artistas ma ON ma.IdMusica = am.IdMusica
        JOIN Artistas ar ON ar.IdArtista = ma.IdArtista
        WHERE am.IdAlbuns = {idAlbum}").FirstOrDefault();

        return nome is string ? nome : "null";
    }

    public JsonResult GetMediaInfo(int id, string tipo)
    {
        if (tipo != null)
        {
            if (tipo == "Album")
            {
                MidiaViewModel model = new()
                {
                    Tipo = tipo,
                    Id = id,
                    Nome = _context.Albuns.Where(a => a.IdAlbuns == id).FirstOrDefault().Nome,
                    Autor = GetArtists(id),
                    CaminhoImagem = _context.Albuns.Where(a => a.IdAlbuns == id).FirstOrDefault().CaminhoImagem,
                };
                return Json(new
                {
                    Tipo = model.Tipo,
                    Id = model.Id,
                    Nome = model.Nome,
                    Autor = model.Autor,
                    CaminhoImagem = model.CaminhoImagem
                });

            }
            if (tipo == "Artista")
            {

            }
            if (tipo == "Podcast")
            {

            }
        }

        return Json(new
        {

        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
