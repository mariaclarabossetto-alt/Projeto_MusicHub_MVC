using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Autores
{
    public int IdAutor { get; set; }

    public string NomeAutor { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CaminhoImagem { get; set; }

    public virtual ICollection<Episodios> IdEpisodio { get; set; } = new List<Episodios>();
}
