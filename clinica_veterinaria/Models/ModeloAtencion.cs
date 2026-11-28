using System.ComponentModel.DataAnnotations;

namespace clinica_veterinaria.Models
{
    public class ModeloAtencion
    {
        public int IdCita { get; set; }
        public string Observaciones { get; set; } = "";
        public string? Diagnostico { get; set; }
        public string? Tratamiento { get; set; }
        public List<int> ServiciosSeleccionados { get; set; } = new List<int>();
        public int? IdMedicamento { get; set; }
        public string? Dosis { get; set; }
        public string? Frecuencia { get; set; }
        public string? Duracion { get; set; }
        public string? Indicaciones { get; set; }
        public string? ClinicaDestino { get; set; }
        public string? MotivoRemision { get; set; }
    }
}