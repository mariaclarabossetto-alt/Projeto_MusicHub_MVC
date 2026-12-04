using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Feat
{
    public int IdFeat { get; set; }

    public int IdArtista { get; set; }

    public virtual Artistas IdArtistaNavigation { get; set; } = null!;

    public virtual ICollection<Musicas> Musicas { get; set; } = new List<Musicas>();
}
