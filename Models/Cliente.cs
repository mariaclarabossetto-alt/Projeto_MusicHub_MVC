using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public virtual Usuario IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<Playlists> IdPlaylist { get; set; } = new List<Playlists>();
}
