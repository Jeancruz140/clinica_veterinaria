namespace clinica_veterinaria.Models
{
    public class Medicamento : AuditoriaEntidad
    {
        public int IdMedicamento { get; set; }
        public string Nombre { get; set; } = "";
        public string Presentacion { get; set; } = "";
        public string? Concentracion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
