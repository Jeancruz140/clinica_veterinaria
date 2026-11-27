using clinica_veterinaria.Models.enums;
namespace clinica_veterinaria.Models
{
    public class Cita: AuditoriaEntidad
    {
        public int IdCita { get; set; }
        public int IdMascota { get; set; }
        public int IdVeterinario { get; set; }
        public int IdServicio { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoCita Estado { get; set; } = EstadoCita.Pendiente;
    }
}
