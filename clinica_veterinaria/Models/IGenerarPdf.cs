namespace clinica_veterinaria.Models
{
    public interface IGenerarPdf
    {
        byte[] GenerarInformeCitas(List<Cita> citas);
    }
}