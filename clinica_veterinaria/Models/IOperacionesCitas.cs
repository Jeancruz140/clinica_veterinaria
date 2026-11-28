namespace clinica_veterinaria.Models
{
    public interface IOperacionesCitas
    {
        void Programar(Cita cita, string? observacion);
        void Reprogramar(Cita cita, string? observacion);
        void Cancelar(int id, string? observacion);
    }
}