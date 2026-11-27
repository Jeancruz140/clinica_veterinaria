namespace clinica_veterinaria.Models
{
    public class Mascota: AuditoriaEntidad
    {
        public int IdMascota { get; set; }
        public int IdPropietario { get; set; }
        public string Nombre { get; set; } = "";
        public string Especie { get; set; } = "";
        public string? Raza { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public bool Activo { get; set; } = true;
    }
}
