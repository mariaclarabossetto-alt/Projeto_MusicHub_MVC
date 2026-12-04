using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Playlists
{
    public int IdPlaylist { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CaminhoCapa { get; set; }

    public DateOnly? DataCriacao { get; set; }

    public DateOnly? DataAtualizacao { get; set; }

    public bool? Visibilidade { get; set; }

    public bool? Excluido { get; set; }

    public virtual ICollection<Cliente> IdCliente { get; set; } = new List<Cliente>();

    public virtual ICollection<Episodios> IdEpisodio { get; set; } = new List<Episodios>();

    public virtual ICollection<Musicas> IdMusica { get; set; } = new List<Musicas>();
}
