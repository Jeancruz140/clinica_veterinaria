namespace clinica_veterinaria.Models
{
    public class HistoriaClinica
    {
        public string NombreMascota { get; set; } = "";
        public List<RegistroHistoriaClinica> Registros { get; set; } = new List<RegistroHistoriaClinica>();
        public Dictionary<int, string> NombresServicios { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> NombresMedicamentos { get; set; } = new Dictionary<int, string>();
    }

    public class RegistroHistoriaClinica
    {
        public Atencion Atencion { get; set; } = new Atencion();
        public List<AtencionServicio> Servicios { get; set; } = new List<AtencionServicio>();
        public List<Receta> Recetas { get; set; } = new List<Receta>();
        public List<Remision> Remisiones { get; set; } = new List<Remision>();
        public decimal Total { get; set; }
    }
}