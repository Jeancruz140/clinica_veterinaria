namespace clinica_veterinaria.Models
{
    public interface IGenerarPdf
    {
        byte[] GenerarInformeCitas(List<Cita> citas, List<Mascota> mascotas, List<Veterinario> veterinarios);
    }
}