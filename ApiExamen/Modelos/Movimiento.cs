using System;
using System.Collections.Generic;

namespace ApiExamen.Modelos;

public partial class Movimiento
{
    public long IdMovimiento { get; set; }

    public string? NroCuenta { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Tipo { get; set; }

    public decimal? Importe { get; set; }

    public virtual Cuenta? NroCuentaNavigation { get; set; }
}
