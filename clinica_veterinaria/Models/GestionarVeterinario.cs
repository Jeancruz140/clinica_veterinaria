using clinica_veterinaria.Data;
using clinica_veterinaria.Models.enums;

namespace clinica_veterinaria.Models
{
    public class GestionarVeterinarios : IGestionar<Veterinario>
    {
        private readonly ClinicaVeterinariaContext contexto;

        public GestionarVeterinarios(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Veterinario> ConsultarTodos()
        {
            return contexto.Veterinarios.ToList();
        }

        public Veterinario? ConsultarId(int id)
        {
            return contexto.Veterinarios.FirstOrDefault(v => v.IdVeterinario == id);
        }

        public void Crear(Veterinario veterinario)
        {
            veterinario.Documento = veterinario.Documento.Trim();
            contexto.Veterinarios.Add(veterinario);
            contexto.SaveChanges();
        }

        public void Actualizar(Veterinario veterinario)
        {
            Veterinario? veterinarioExistente = ConsultarId(veterinario.IdVeterinario);
            if (veterinarioExistente is null)
            {
                throw new Exception("El veterinario no existe.");
            }

            veterinarioExistente.Documento = veterinario.Documento.Trim();
            veterinarioExistente.Nombre = veterinario.Nombre.Trim();
            veterinarioExistente.Apellido = veterinario.Apellido.Trim();
            veterinarioExistente.Correo = veterinario.Correo?.Trim();
            veterinarioExistente.Telefono = veterinario.Telefono?.Trim();
            veterinarioExistente.FechaModificacion = DateTime.UtcNow;
            contexto.SaveChanges();
        }

        public void CambiarEstado(int id)
        {
            Veterinario? veterinario = ConsultarId(id);
            if (veterinario is null)
            {
                throw new Exception("El veterinario no existe.");
            }

            if (veterinario.Activo && contexto.Citas.Any(cita =>
                cita.IdVeterinario == id && cita.Estado == EstadoCita.Pendiente))
            {
                throw new Exception("El veterinario tiene citas pendientes.");
            }

            veterinario.Activo = !veterinario.Activo;
            veterinario.FechaModificacion = DateTime.UtcNow;
            contexto.SaveChanges();
        }
    }
}