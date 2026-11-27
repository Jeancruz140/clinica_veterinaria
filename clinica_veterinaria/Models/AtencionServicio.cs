namespace clinica_veterinaria.Models
{
    public class AtencionServicio: AuditoriaEntidad
    {
        public int IdAtencionServicio { get; set; }
        public int IdAtencion { get; set; }
        public int IdServicio { get; set; }
        public decimal Costo { get; set; }
    }
}
