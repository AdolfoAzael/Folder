using System;
using System.Collections.Generic;

namespace ApiExamen.Modelos;

public partial class Cuenta
{
    public long IdCuenta { get; set; }

    public string NroCuenta { get; set; } = null!;

    public string? Tipo { get; set; }

    public string? Moneda { get; set; }

    public string? Nombre { get; set; }

    public decimal? Saldo { get; set; }

    public virtual ICollection<Movimiento> Movimientos { get; } = new List<Movimiento>();
}
