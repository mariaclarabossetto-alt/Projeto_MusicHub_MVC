using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Musicas
{
    public int IdMusica { get; set; }

    public string NomeMusica { get; set; } = null!;

    public string? Genero { get; set; }

    public string? Produtora { get; set; }

    public string? Compositor { get; set; }

    public DateOnly? DataLancamento { get; set; }

    public string? CaminhoAudio { get; set; }

    public string? Gravadora { get; set; }

    public bool? ConteudoExplicito { get; set; }

    public bool? Excluido { get; set; }

    public int IdFeat { get; set; }

    public virtual Feat IdFeatNavigation { get; set; } = null!;

    public virtual ICollection<Albuns> IdAlbuns { get; set; } = new List<Albuns>();

    public virtual ICollection<Artistas> IdArtista { get; set; } = new List<Artistas>();

    public virtual ICollection<Playlists> IdPlaylist { get; set; } = new List<Playlists>();
}
