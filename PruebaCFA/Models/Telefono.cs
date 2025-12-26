using System;
using System.Collections.Generic;

namespace PruebaCFA.Models;

public partial class Telefono
{
    public int IdTelefono { get; set; }

    public int CodigoCliente { get; set; }

    public string TipoTelefono { get; set; } = null!;

    public long Telefono1 { get; set; }

    public virtual Cliente CodigoClienteNavigation { get; set; } = null!;
}
