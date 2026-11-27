namespace clinica_veterinaria.Models
{
    public class Remision: AuditoriaEntidad
    {
        public int IdRemision { get; set; }
        public int IdAtencion { get; set; }
        public string ClinicaDestino { get; set; } = "";
        public string Observaciones { get; set; } = "";
    }
}
