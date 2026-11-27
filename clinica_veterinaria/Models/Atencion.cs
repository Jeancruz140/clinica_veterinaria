namespace clinica_veterinaria.Models
{
    public class Atencion: AuditoriaEntidad
    {
        public int IdAtencion { get; set; }
        public int IdCita { get; set; }
        public DateTime FechaAtencion { get; set; }
        public string Observaciones { get; set; } = "";
        public string? Diagnostico { get; set; }
        public string? Tratamiento { get; set; }
    }
}
