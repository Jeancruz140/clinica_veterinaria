using clinica_veterinaria.Data;
namespace clinica_veterinaria.Models
{
    public class GestionarPropietarios : IGestionar<Propietario>
    {
        private readonly ClinicaVeterinariaContext contexto;
        public GestionarPropietarios(ClinicaVeterinariaContext context)
        {
            contexto = context;
        }
        public List<Propietario> ConsultarTodos()
        {
            return contexto.Propietarios.ToList();
        }
        public Propietario? ConsultarId(int id)
        {
            return contexto.Propietarios.FirstOrDefault(p => p.IdPropietario == id);
        }
        public void Crear(Propietario propietario)
        {
            propietario.Documento = propietario.Documento.Trim();
            contexto.Propietarios.Add(propietario);
            contexto.SaveChanges();
        }

        public void Actualizar(Propietario propietario)
        {
            Propietario? propietarioExistente = ConsultarId(propietario.IdPropietario);
            if (propietarioExistente == null)
            {
                throw new Exception("El propietario no existe.");
            }

            propietarioExistente.Documento = propietario.Documento.Trim();
            propietarioExistente.Nombre = propietario.Nombre.Trim();
            propietarioExistente.Apellido = propietario.Apellido.Trim();
            propietarioExistente.Correo = propietario.Correo?.Trim();
            propietarioExistente.Telefono = propietario.Telefono?.Trim();
            propietarioExistente.FechaModificacion = DateTime.UtcNow;
            contexto.SaveChanges();
        }

        public void CambiarEstado(int id)
        {
            Propietario? propietario = ConsultarId(id);
            if (propietario is null)
            {
                throw new Exception("El propietario no existe.");
            }
            if (propietario.Activo && contexto.Mascotas.Any(m =>
                m.IdPropietario == id && m.Activo))
            {
                throw new Exception("No se puede inactivar a un propietario que tiene mascotas activas.");
            }

            propietario.Activo = !propietario.Activo;
            propietario.FechaModificacion = DateTime.UtcNow;

            contexto.SaveChanges();
        }
    }
}
