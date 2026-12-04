using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Albuns
{
    public int IdAlbuns { get; set; }

    public string Nome { get; set; } = null!;

    public string? CaminhoImagem { get; set; }

    public DateOnly? DataCriacao { get; set; }

    public string? Genero { get; set; }

    public virtual ICollection<Musicas> IdMusica { get; set; } = new List<Musicas>();
}
