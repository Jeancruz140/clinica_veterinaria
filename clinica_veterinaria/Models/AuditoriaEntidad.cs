namespace clinica_veterinaria.Models
{
    public abstract class AuditoriaEntidad
    {
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public int? UsuarioCreacionId { get; set; }
        public int? UsuarioModificacionId { get; set; }
    }
}
