using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Podcasts
{
    public int IdPodcast { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CaminhoImagem { get; set; }

    public DateOnly? DataCriação { get; set; }

    public virtual ICollection<Episodios> IdEpisodio { get; set; } = new List<Episodios>();
}
