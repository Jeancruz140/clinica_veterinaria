namespace clinica_veterinaria.Models
{
    public interface IGestionarInformes
    {
        List<Cita> ConsultarCitas(DatosInforme parametros);
        List<DatosServicioPrestado> ConsultarServiciosPrestados(DateOnly? fechaInicial, DateOnly? fechaFinal);
        List<DatosDemandaVeterinario> ConsultarDemandaVeterinarios(List<Cita> citas);
        List<DatosDemandaHorario> ConsultarDemandaHorarios(List<Cita> citas);
    }
}
