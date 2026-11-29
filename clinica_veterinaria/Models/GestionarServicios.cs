using clinica_veterinaria.Data;
using clinica_veterinaria.Models.enums;

namespace clinica_veterinaria.Models
{
    public class GestionarServicios : IGestionar<Servicio>
    {
        private readonly ClinicaVeterinariaContext contexto;

        public GestionarServicios(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Servicio> ConsultarTodos()
        {
            return contexto.Servicios.ToList();
        }

        public Servicio? ConsultarId(int id)
        {
            return contexto.Servicios.FirstOrDefault(s => s.IdServicio == id);
        }

        public void Crear(Servicio servicio)
        {
            servicio.Nombre = servicio.Nombre.Trim();
            servicio.Descripcion = servicio.Descripcion?.Trim();
            contexto.Servicios.Add(servicio);
            contexto.SaveChanges();
        }

        public void Actualizar(Servicio servicio)
        {
            Servicio? existente = ConsultarId(servicio.IdServicio);
            if (existente is null)
            {
                throw new Exception("El servicio no existe.");
            }

            existente.Nombre = servicio.Nombre.Trim();
            existente.Descripcion = servicio.Descripcion?.Trim();
            existente.Costo = servicio.Costo;
            existente.DuracionHoras = servicio.DuracionHoras;
            existente.FechaModificacion = DateTime.UtcNow;

            contexto.SaveChanges();
        }

        public void CambiarEstado(int id)
        {
            Servicio? servicio = ConsultarId(id);
            if (servicio is null)
            {
                throw new Exception("El servicio no existe.");
            }

            if (servicio.Activo && contexto.Citas.Any(c =>
                c.IdServicio == id && c.Estado == EstadoCita.Pendiente))
            {
                throw new Exception("El servicio tiene citas pendientes.");
            }

            servicio.Activo = !servicio.Activo;
            servicio.FechaModificacion = DateTime.UtcNow;

            contexto.SaveChanges();
        }
    }
}