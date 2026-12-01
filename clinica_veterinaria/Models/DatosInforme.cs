using clinica_veterinaria.Models.enums;

namespace clinica_veterinaria.Models
{
    public class DatosInforme
    {
        public DateOnly? FechaInicial { get; set; }
        public DateOnly? FechaFinal { get; set; }
        public EstadoCita? Estado { get; set; }
        public int? IdServicio { get; set; }
        public int? IdVeterinario { get; set; }
        public List<Cita> Citas { get; set; } = new List<Cita>();
        public Dictionary<int, string> NombresServicios { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, string> NombresVeterinarios { get; set; } = new Dictionary<int, string>();
        public List<DatosServicioPrestado> ServiciosPrestados { get; set; } =new List<DatosServicioPrestado>();
        public List<DatosDemandaVeterinario> DemandaVeterinarios { get; set; } =new List<DatosDemandaVeterinario>();
        public List<DatosDemandaHorario> DemandaHorarios { get; set; } =new List<DatosDemandaHorario>();
    }

    public class DatosServicioPrestado
    {
        public string NombreServicio { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }

    public class DatosDemandaVeterinario
    {
        public string NombreVeterinario { get; set; } = "";
        public int CantidadCitas { get; set; }
    }
    public class DatosDemandaHorario
    {
        public int HoraInicio { get; set; }
        public int CantidadCitas { get; set; }
    }
}
