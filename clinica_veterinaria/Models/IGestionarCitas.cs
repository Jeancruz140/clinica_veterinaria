namespace clinica_veterinaria.Models
{
    public interface IGestionarCitas : IConsultar<Cita>
    {
        List<Mascota> ConsultarMascotas();
        List<Veterinario> ConsultarVeterinarios();
        List<Servicio> ConsultarServicios();
        List<HorarioVeterinario> ConsultarHorarios();
        List<MovimientoCita> ConsultarMovimientos(int id);
        List<Medicamento> ConsultarMedicamentos();
    }
}