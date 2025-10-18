using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Peluqueria_Canina.Models.ViewModels
{
    public class MascotaVm
    {
        public int IdMascota { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombreMascota { get; set; } = null!;

        public string? Raza { get; set; }
        public string? Color { get; set; }
        public string? Alergico { get; set; }

        [DisplayName("Atención Especial")]
        public string? AtencionEspecial { get; set; }

        public string? Observaciones { get; set; }

        [Required(ErrorMessage = "El DNI del dueño es obligatorio")]
        [DisplayName("DNI del Dueño")]
        public string DuenioDni { get; set; }

        public string? ImagenActual { get; set; } // <-- AÑADE ESTA LÍNEA
    }
}
