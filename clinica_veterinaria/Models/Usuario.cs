using Microsoft.EntityFrameworkCore;

namespace clinica_veterinaria.Models
{
    [Index(nameof(Correo), IsUnique = true)]
    public class Usuario : Persona
    {
        public int IdUsuario { get; set; }
        public string Contraseña { get; set; } = "";

    }
}
