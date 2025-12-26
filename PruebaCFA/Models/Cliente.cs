using System;
using System.Collections.Generic;

namespace PruebaCFA.Models;

public partial class Cliente
{
    public int Codigo { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public int NumeroDocumento { get; set; }

    public string Nombres { get; set; } = null!;

    public string Apellido1 { get; set; } = null!;

    public string? Apellido2 { get; set; }

    public string Genero { get; set; } = null!;

    public DateTime FechaNacimiento { get; set; }

    public string Email { get; set; } = null!;

    public virtual ICollection<Direccione> Direcciones { get; set; } = new List<Direccione>();

    public virtual ICollection<Telefono> Telefonos { get; set; } = new List<Telefono>();
}
