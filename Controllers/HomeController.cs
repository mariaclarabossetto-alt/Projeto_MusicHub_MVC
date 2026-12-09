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
    [HttpPost]
    public void PlayerRetardar()
    {
        Musicas? musicaAtual = _context.Musicas.FirstOrDefault(m => m.IdMusica == 1);
        if(musicaAtual != null)
        {
            MidiaViewModel model = new()
            {
                Autor = _context.Artistas.FirstOrDefault(u => musicaAtual.IdArtista.Any(m => m.IdArtista == u.IdArtista))!.NomeAutor,
                CaminhoImagem = musicaAtual.CaminhoAudio,
                Id = musicaAtual.IdMusica,
                Nome = musicaAtual.NomeMusica,
                Tipo = "Album"

            };
        }
        else
        {
            musicaAtual = new();
        }
        ViewBag.MusicaAtualPlayer = musicaAtual;
        ViewBag.LetraMusicaPlayerLateral = "opcao1";
    }
    [HttpPost]
    public void PlayerPlayPause()
    {
        var musicaAtual = _context.Musicas.Where(m => m.IdMusica == 2);
        ViewBag.MusicaAtualPlayer = musicaAtual;
        ViewBag.LetraMusicaPlayerLateral = "opcao2";
    }

    [HttpPost]
    public void PlayerAvancar()
    {
        var musicaAtual = _context.Musicas.Where(m => m.IdMusica == 3);
        ViewBag.MusicaAtualPlayer = musicaAtual;
        ViewBag.LetraMusicaPlayerLateral = "opcao3";
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
