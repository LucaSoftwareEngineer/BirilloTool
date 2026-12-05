using System;
using System.Collections.Generic;

namespace BirilloToolApi.Models;

public partial class Alimentazione
{
    public long Id { get; set; }

    public long? Tipo { get; set; }

    public DateOnly? Data { get; set; }

    public TimeOnly? Ora { get; set; }

    public virtual TipoAlimentazione? TipoNavigation { get; set; }
}
