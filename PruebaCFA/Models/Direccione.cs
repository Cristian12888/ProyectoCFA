using System;
using System.Collections.Generic;

namespace PruebaCFA.Models;

public partial class Direccione
{
    public int IdDireccion { get; set; }

    public int CodigoCliente { get; set; }

    public string TipoDireccion { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public virtual Cliente CodigoClienteNavigation { get; set; } = null!;
}
