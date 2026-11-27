using clinica_veterinaria.Data;

namespace clinica_veterinaria.Models
{
    public class GestionarMascotas : IGestionar<Mascota>
    {
        private readonly ClinicaVeterinariaContext contexto;

        public GestionarMascotas(ClinicaVeterinariaContext context)
        {
            contexto = context;
        }

        public List<Mascota> ConsultarTodos()
        {
            return contexto.Mascotas.ToList();
        }

        public Mascota? ConsultarId(int id)
        {
            return contexto.Mascotas.FirstOrDefault(m => m.IdMascota == id);
        }

        public void Crear(Mascota mascota)
        {
            ValidarPropietarioActivo(mascota.IdPropietario);
            contexto.Mascotas.Add(mascota);
            contexto.SaveChanges();
        }

        public void Actualizar(Mascota mascota)
        {
            var mascotaExistente = ConsultarId(mascota.IdMascota)
                ?? throw new Exception("La mascota no existe.");
            if (mascotaExistente.Activo || mascotaExistente.IdPropietario != mascota.IdPropietario)
            {
                ValidarPropietarioActivo(mascota.IdPropietario);
            }

            mascotaExistente.IdPropietario = mascota.IdPropietario;
            mascotaExistente.Nombre = mascota.Nombre.Trim();
            mascotaExistente.Especie = mascota.Especie.Trim();
            mascotaExistente.Raza = mascota.Raza?.Trim();
            mascotaExistente.FechaNacimiento = mascota.FechaNacimiento;
            mascotaExistente.FechaModificacion = DateTime.UtcNow;
            contexto.SaveChanges();
        }

        public void CambiarEstado(int id)
        {
            var mascota = ConsultarId(id)
                ?? throw new Exception("La mascota no existe.");

            if (!mascota.Activo)
            {
                ValidarPropietarioActivo(mascota.IdPropietario);
            }

            mascota.Activo = !mascota.Activo;
            mascota.FechaModificacion = DateTime.UtcNow;

            contexto.SaveChanges();
        }

        private void ValidarPropietarioActivo(int idPropietario)
        {
            if (!contexto.Propietarios.Any(p => p.IdPropietario == idPropietario && p.Activo))
            {
                throw new Exception("El propietario no está activo.");
            }
        }
    }
}