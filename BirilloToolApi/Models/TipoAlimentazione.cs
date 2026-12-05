using System;
using System.Collections.Generic;

namespace BirilloToolApi.Models;

public partial class TipoAlimentazione
{
    public long Id { get; set; }

    public string? Nome { get; set; }

    public virtual ICollection<Alimentazione> Alimentaziones { get; set; } = new List<Alimentazione>();
}
