using clinica_veterinaria.Models.enums;
namespace clinica_veterinaria.Models
{
    public class MovimientoCita: AuditoriaEntidad
    {
        public int IdMovimientoCita { get; set; }
        public int IdCita { get; set; }
        public TipoMovimientoCita TipoMovimiento { get; set; }
        public DateTime? FechaInicioAnterior { get; set; }
        public DateTime? FechaFinAnterior { get; set; }
        public int? VeterinarioAnteriorId { get; set; }
        public DateTime FechaInicioNueva { get; set; }
        public DateTime FechaFinNueva { get; set; }
        public int VeterinarioNuevoId { get; set; }
        public string? Observacion { get; set; }
    }
}
