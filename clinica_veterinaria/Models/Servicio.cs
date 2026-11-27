using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace clinica_veterinaria.Models
{
    [Index(nameof(Nombre), IsUnique = true)]
    public class Servicio: AuditoriaEntidad
    {
        public int IdServicio { get; set; }
        [Required(ErrorMessage = "El nombre del servicio es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre del servicio no puede tener más de 100 caracteres")]
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
        public decimal Costo { get; set; }
        [Range(1, 3, ErrorMessage = "La duración del servicio debe ser entre 1 y 3 horas")]
        public int DuracionHoras { get; set; }
        public bool Activo { get; set; } = true;
    }
}
