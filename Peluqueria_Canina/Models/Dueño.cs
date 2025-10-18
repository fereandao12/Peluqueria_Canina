using System;
using System.Collections.Generic;

namespace Peluqueria_Canina.Models;

public partial class Dueño
{
    public int IdDuenio { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Celular { get; set; }

    public string Dni { get; set; } = null!;

    public virtual ICollection<Mascota> Mascota { get; set; } = new List<Mascota>();
}
