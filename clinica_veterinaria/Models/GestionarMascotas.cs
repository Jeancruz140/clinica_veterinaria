using clinica_veterinaria.Data;
using clinica_veterinaria.Models.enums;

namespace clinica_veterinaria.Models
{
    public class GestionarMascotas : IGestionar<Mascota>, IConsultarHistoria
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
            Mascota? mascotaExistente = ConsultarId(mascota.IdMascota);
            if (mascotaExistente is null)
            {
                throw new Exception("La mascota no existe.");
            }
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
            Mascota? mascota = ConsultarId(id);
            if (mascota is null)
            {
                throw new Exception("La mascota no existe.");
            }

            if (!mascota.Activo)
            {
                ValidarPropietarioActivo(mascota.IdPropietario);
            }

            mascota.Activo = !mascota.Activo;
            mascota.FechaModificacion = DateTime.UtcNow;

            contexto.SaveChanges();
        }

        public HistoriaClinica ConsultaHistoriaClinica(Mascota mascota)
        {
            List<Cita> citasMascota = contexto.Citas.
                Where(c => c.IdMascota == mascota.IdMascota && c.Estado == EstadoCita.Atendida)
                .ToList();

            // obtiene las atenciones de las citas
            List<Atencion> atenciones = new List<Atencion>();
            foreach (Cita cita in citasMascota)
            {
                Atencion? atencion = contexto.Atenciones
                    .FirstOrDefault(a => a.IdCita == cita.IdCita);
                if (atencion is not null)
                {
                    atenciones.Add(atencion);
                }
            }
            atenciones = atenciones.OrderByDescending(a => a.FechaAtencion).ToList();

            // obtiene el detalle de cada atencion
            List<int> idsAtenciones = atenciones
                .Select(atencion => atencion.IdAtencion).ToList();
            List<AtencionServicio> servicios = contexto.AtencionesServicios
                .Where(servicio => idsAtenciones.Contains(servicio.IdAtencion))
                .ToList();
            List<Receta> recetas = contexto.Receta
                .Where(receta => idsAtenciones.Contains(receta.IdAtencion))
                .ToList();
            List<Remision> remisiones = contexto.Remision
                .Where(remision => idsAtenciones.Contains(remision.IdAtencion))
                .ToList();

            // ontengo los ids de los registros para consultar su nombre
            List<int> idsMedicamentos = recetas.Select(receta => receta.IdMedicamento).Distinct().ToList();
            List<int> idsServicios = servicios.Select(servicio => servicio.IdServicio).Distinct().ToList();
            
            //empiezo a registrar historia
            HistoriaClinica historia = new HistoriaClinica();
            historia.NombreMascota = mascota.Nombre;
            historia.NombresMedicamentos = contexto.Medicamentos
                .Where(m => idsMedicamentos.Contains(m.IdMedicamento))
                .ToDictionary(m => m.IdMedicamento, m => m.Nombre);
            historia.NombresServicios = contexto.Servicios
                .Where(s => idsServicios.Contains(s.IdServicio))
                .ToDictionary(s => s.IdServicio, s => s.Nombre);
            foreach(Atencion atencionServicio in atenciones)
            {
                RegistroHistoriaClinica registroHistoria = new RegistroHistoriaClinica();
                int idAtencion = atencionServicio.IdAtencion;
                registroHistoria.Atencion = atencionServicio;
                registroHistoria.Recetas = recetas.Where(r => r.IdAtencion == idAtencion).ToList();
                registroHistoria.Remisiones = remisiones.Where(r => r.IdAtencion == idAtencion).ToList();
                registroHistoria.Servicios = servicios.Where(s => s.IdAtencion == idAtencion).ToList();
                registroHistoria.Total = registroHistoria.Servicios.Sum(s => s.Costo);
                historia.Registros.Add(registroHistoria);
            }

            return historia;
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