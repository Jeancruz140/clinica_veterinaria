namespace clinica_veterinaria.Models
{
    public class Receta: AuditoriaEntidad
    {
        public int IdReceta { get; set; }
        public int IdAtencion { get; set; }
        public int IdMedicamento { get; set; }
        public string Dosis { get; set; } = "";
        public string Frecuencia { get; set; } = "";
        public string Duracion { get; set; } = "";
        public string? Indicaciones { get; set; }
    }
}
