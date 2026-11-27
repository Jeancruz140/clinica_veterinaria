using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
namespace clinica_veterinaria.Models
{
    [Index(nameof(Documento), IsUnique = true)]
    public class Veterinario : Persona
    {
        public int IdVeterinario { get; set; }
        [Required(ErrorMessage = "El documento es obligatorio")]
        [StringLength(10, ErrorMessage = "El documento no puede tener más de 10 caracteres")]
        public string Documento { get; set; } = "";
    }
}
