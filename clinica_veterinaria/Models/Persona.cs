using System.ComponentModel.DataAnnotations;

namespace clinica_veterinaria.Models
{
    public abstract class Persona: AuditoriaEntidad
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = "";
        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; } = "";
        [EmailAddress(ErrorMessage = "Correo inválido")]
        public string? Correo { get; set; }
        [StringLength(10, ErrorMessage = "El teléfono no puede tener más de 10 digitos")]
        public string? Telefono { get; set; }
        public bool Activo { get; set; } = true;
    }
}
