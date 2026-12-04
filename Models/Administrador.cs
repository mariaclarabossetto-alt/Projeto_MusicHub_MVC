using System;
using System.Collections.Generic;

namespace Projeto_MusicHub.Models;

public partial class Administrador
{
    public int IdAdmin { get; set; }

    public virtual Usuario IdAdminNavigation { get; set; } = null!;
}
