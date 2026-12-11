using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projeto_MusicHub.Models;

public partial class Artistas
{
    public int IdArtista { get; set; }

    public string NomeAutor { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? Genero { get; set; }
    
    public string? CaminhoImagem { get; set; }

    public virtual ICollection<Feat> Feat { get; set; } = new List<Feat>();

    public virtual ICollection<Musicas> IdMusica { get; set; } = new List<Musicas>();
}
