using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.ViewModels;

namespace Projeto_MusicHub.Controllers;

public class PesquisaController : Controller
{
    private readonly AppDbContext _context;

    public PesquisaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Resultados(string busca = "", string tipo = "")
    {
        busca = (busca ?? "").Trim();
        tipo = tipo ?? "";
        var resultados = new List<MidiaViewModel>();

        if (busca == "" && tipo == "")
            return PartialView("_Resultados", resultados);

        if (tipo == "" || tipo == "Musica")
            resultados.AddRange(_context.Musicas
                .Where(m => m.Excluido != true && (m.NomeMusica.Contains(busca)
                    || (m.Genero ?? "").Contains(busca)
                    || (m.Compositor ?? "").Contains(busca)
                    || m.IdArtista.Any(a => a.NomeAutor.Contains(busca))))
                .OrderBy(m => m.NomeMusica).Take(15)
                .Select(m => new MidiaViewModel { Nome = m.NomeMusica, Tipo = "Música" }));

        if (tipo == "" || tipo == "Artista")
            resultados.AddRange(_context.Artistas
                .Where(a => a.NomeAutor.Contains(busca) || (a.Genero ?? "").Contains(busca))
                .OrderBy(a => a.NomeAutor).Take(15)
                .Select(a => new MidiaViewModel { Nome = a.NomeAutor, Tipo = "Artista" }));

        if (tipo == "" || tipo == "Album")
            resultados.AddRange(_context.Albuns
                .Where(a => a.Nome.Contains(busca) || (a.Genero ?? "").Contains(busca)
                    || a.IdMusica.Any(m => m.Excluido != true && m.IdArtista.Any(ar => ar.NomeAutor.Contains(busca))))
                .OrderBy(a => a.Nome).Take(15)
                .Select(a => new MidiaViewModel { Nome = a.Nome, Tipo = "Álbum" }));

        if (tipo == "" || tipo == "Podcast")
            resultados.AddRange(_context.Podcasts
                .Where(p => p.Nome.Contains(busca) || (p.Descricao ?? "").Contains(busca))
                .OrderBy(p => p.Nome).Take(15)
                .Select(p => new MidiaViewModel { Nome = p.Nome, Tipo = "Podcast" }));

        if (tipo == "" || tipo == "Episodio")
            resultados.AddRange(_context.Episodios
                .Where(e => e.Excluido != true && (e.Nome.Contains(busca)
                    || (e.Categoria ?? "").Contains(busca)
                    || e.IdPodcast.Any(p => p.Nome.Contains(busca))
                    || e.IdAutor.Any(a => a.NomeAutor.Contains(busca))))
                .OrderBy(e => e.Nome).Take(15)
                .Select(e => new MidiaViewModel { Nome = e.Nome, Tipo = "Episódio" }));

        if (tipo == "" || tipo == "Autor")
            resultados.AddRange(_context.Autores
                .Where(a => a.NomeAutor.Contains(busca))
                .OrderBy(a => a.NomeAutor).Take(15)
                .Select(a => new MidiaViewModel { Nome = a.NomeAutor, Tipo = "Autor" }));

        if (tipo == "" || tipo == "Playlist")
            resultados.AddRange(_context.Playlists
                .Where(p => p.Visibilidade == true && p.Excluido != true
                    && (p.Nome.Contains(busca) || (p.Descricao ?? "").Contains(busca)))
                .OrderBy(p => p.Nome).Take(15)
                .Select(p => new MidiaViewModel { Nome = p.Nome, Tipo = "Playlist" }));

        return PartialView("_Resultados", resultados);
    }
}
