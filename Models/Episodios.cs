using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Episodios
{
    public int IdEpisodio { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? Categoria { get; set; }

    public string? CaminhoAudio { get; set; }

    public int? Numero { get; set; }

    public int? Temporada { get; set; }

    public DateOnly? DataCriacao { get; set; }

    public bool? Excluido { get; set; }

    public string? CaminhoImagem { get; set; }

    public virtual ICollection<Autores> IdAutor { get; set; } = new List<Autores>();

    public virtual ICollection<Playlists> IdPlaylist { get; set; } = new List<Playlists>();

    public virtual ICollection<Podcasts> IdPodcast { get; set; } = new List<Podcasts>();
}
