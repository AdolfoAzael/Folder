using System;
using System.Collections.Generic;

namespace ApiExamen.Modelos;

public partial class TipoDeCambio
{
    public long IdTipoCambio { get; set; }

    public double? Oficial { get; set; }

    public double? Paralelo { get; set; }
}
