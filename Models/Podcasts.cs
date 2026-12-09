using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto_MusicHub.Models;

public partial class Podcasts
{
    public int IdPodcast { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CaminhoImagem { get; set; }

    [Column("DataCriação")]
    public DateOnly? DataCriacao { get; set; }

    public virtual ICollection<Episodios> IdEpisodio { get; set; } = new List<Episodios>();
}
