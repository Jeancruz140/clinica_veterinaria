using clinica_veterinaria.Models.enums;
using Microsoft.EntityFrameworkCore;

namespace clinica_veterinaria.Models
{
    [Index(nameof(Correo), IsUnique = true)]
    public class Usuario : Persona
    {
        public int IdUsuario { get; set; }
        public string Contraseña { get; set; } = "";
        public RolUsuario Rol { get; set; }
        public int? IdPropietario { get; set; }
        public int? IdVeterinario { get; set; }

    }
}
