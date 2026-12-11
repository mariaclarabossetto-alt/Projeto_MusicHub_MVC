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
        var albuns = await _context.Albuns.ToListAsync();
        List<MidiaViewModel> albumList = new();

        foreach (Albuns a in albuns)
        {
            albumList.Add(new MidiaViewModel
            {
                Tipo = "Album",
                Id = a.IdAlbuns,
                Nome = a.Nome,
                Autor = GetArtists(a.IdAlbuns),
                CaminhoImagem = NormalizarCaminho(a.CaminhoImagem)
            });
        }
        ViewBag.AlbunsIndex = albumList;

        var artistas = await _context.Artistas.ToListAsync();
        List<MidiaViewModel> artistaList = new();
        foreach (Artistas a in artistas)
        {
            artistaList.Add(new MidiaViewModel
            {
                Tipo = "Artista",
                Id = a.IdArtista,
                Nome = a.NomeAutor,
                Autor = null,
                CaminhoImagem = NormalizarCaminho(a.CaminhoImagem)
            });
        }
        ViewBag.ArtistasIndex = artistaList;

        var podcasts = await _context.Podcasts.ToListAsync();
        List<MidiaViewModel> podcastList = new();
        foreach (Podcasts p in podcasts)
        {
            podcastList.Add(new MidiaViewModel
            {
                Tipo = "Podcast",
                Id = p.IdPodcast,
                Nome = p.Nome,
                CaminhoImagem = NormalizarCaminho(p.CaminhoImagem)
            });
        }
        ViewBag.PodcastsIndex = podcastList;

        return View();
    }

    private string GetArtists(int idAlbum)
    {
        var nomes = _context.Database.SqlQuery<string>($@"
            SELECT DISTINCT ar.NomeAutor AS Value
            FROM Albuns_Musicas am
            JOIN Musicas_Artistas ma ON ma.IdMusica = am.IdMusica
            JOIN Artistas ar ON ar.IdArtista = ma.IdArtista
            WHERE am.IdAlbuns = {idAlbum}").ToList();

        return nomes.Count > 0 ? string.Join(", ", nomes) : "Artista desconhecido";
    }

    private static string? NormalizarCaminho(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho)) return null;

        caminho = caminho.Trim();
        if (caminho.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            caminho.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            caminho.StartsWith("/"))
        {
            return caminho;
        }

        return "/" + caminho.TrimStart('~', '/');
    }

    [HttpPost]
    public async Task<JsonResult> GetMediaInfo(int id, string tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
            return Json(new { sucesso = false });

        if (tipo == "Album")
        {
            var album = await _context.Albuns
                .Include(a => a.IdMusica)
                    .ThenInclude(m => m.IdArtista)
                .FirstOrDefaultAsync(a => a.IdAlbuns == id);

            if (album == null)
                return Json(new { sucesso = false });

            var capaAlbum = NormalizarCaminho(album.CaminhoImagem);
            var autorAlbum = GetArtists(id);

            var faixas = album.IdMusica
                .Where(m => !m.Excluido)
                .OrderBy(m => m.IdMusica)
                .Select(m => new
                {
                    id = m.IdMusica,
                    nome = m.NomeMusica,
                    autor = m.IdArtista.Any()
                        ? string.Join(", ", m.IdArtista.Select(ar => ar.NomeAutor))
                        : autorAlbum,
                    caminhoAudio = NormalizarCaminho(m.CaminhoAudio),
                    caminhoImagem = capaAlbum,
                    descricao = string.Join(" • ", new[] { m.Genero, m.Compositor != null ? $"Comp.: {m.Compositor}" : null }
                        .Where(s => !string.IsNullOrWhiteSpace(s)))
                })
                .ToList();

            return Json(new
            {
                sucesso = true,
                tipo = "Album",
                id = album.IdAlbuns,
                nome = album.Nome,
                autor = autorAlbum,
                caminhoImagem = capaAlbum,
                descricao = faixas.Count > 0 ? $"Álbum • {faixas.Count} faixa(s)" : "Nenhuma música vinculada a este álbum.",
                faixas
            });
        }

        if (tipo == "Musica")
        {
            var musica = await _context.Musicas
                .Include(m => m.IdArtista)
                .Include(m => m.IdAlbuns)
                .FirstOrDefaultAsync(m => m.IdMusica == id);

            if (musica == null)
                return Json(new { sucesso = false });

            var autor = musica.IdArtista.Any()
                ? string.Join(", ", musica.IdArtista.Select(a => a.NomeAutor))
                : "Artista desconhecido";

            var capa = NormalizarCaminho(musica.IdAlbuns.FirstOrDefault()?.CaminhoImagem);
            var descricao = string.Join(" • ", new[] { musica.Genero, musica.Compositor != null ? $"Comp.: {musica.Compositor}" : null }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

            return Json(new
            {
                sucesso = true,
                tipo = "Musica",
                id = musica.IdMusica,
                nome = musica.NomeMusica,
                autor,
                caminhoImagem = capa,
                descricao,
                faixas = new[]
                {
                    new
                    {
                        id = musica.IdMusica,
                        nome = musica.NomeMusica,
                        autor,
                        caminhoAudio = NormalizarCaminho(musica.CaminhoAudio),
                        caminhoImagem = capa,
                        descricao
                    }
                }
            });
        }

        if (tipo == "Podcast")
        {
            var podcast = await _context.Podcasts
                .FirstOrDefaultAsync(p => p.IdPodcast == id);

            if (podcast == null)
                return Json(new { sucesso = false });

            var capaPodcast = NormalizarCaminho(podcast.CaminhoImagem);

            var episodios = await _context.Episodios
                .Where(e => e.IdPodcast.Any(p => p.IdPodcast == id))
                .OrderBy(e => e.IdEpisodio)
                .ToListAsync();

            var faixas = episodios.Select(e => new
            {
                id = e.IdEpisodio,
                nome = e.Nome,
                autor = podcast.Nome,
                caminhoAudio = NormalizarCaminho(e.CaminhoAudio),
                caminhoImagem = NormalizarCaminho(e.CaminhoImagem) ?? capaPodcast,
                descricao = e.Descricao ?? podcast.Descricao ?? string.Empty
            }).ToList();

            return Json(new
            {
                sucesso = true,
                tipo = "Podcast",
                id = podcast.IdPodcast,
                nome = podcast.Nome,
                autor = "Podcast",
                caminhoImagem = capaPodcast,
                descricao = faixas.Count > 0
                    ? $"Podcast • {faixas.Count} episódio(s)"
                    : "Nenhum episódio cadastrado para este podcast.",
                faixas
            });
        }

        return Json(new { sucesso = false });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}