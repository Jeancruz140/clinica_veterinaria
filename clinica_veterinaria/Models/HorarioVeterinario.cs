namespace clinica_veterinaria.Models
{
    public class HorarioVeterinario: AuditoriaEntidad
    {
        public int IdHorarioVeterinario { get; set; }
        public int VeterinarioId { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool Activo { get; set; } = true;
    }
}
