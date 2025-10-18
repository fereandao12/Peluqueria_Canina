using System;
using System.Collections.Generic;

namespace Peluqueria_Canina.Models;

public partial class Mascota
{
    public int IdMascota { get; set; }

    public string NombreMascota { get; set; } = null!;

    public string? Raza { get; set; }

    public string? Color { get; set; }

    public string? Alergico { get; set; }

    public string? AtencionEspecial { get; set; }

    public string? Observaciones { get; set; }

    public int? IdDuenio { get; set; }

    public string? Imagen { get; set; }

    public virtual Dueño? oDuenio { get; set; }
}
