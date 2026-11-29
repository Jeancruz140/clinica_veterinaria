using clinica_veterinaria.Data;
using clinica_veterinaria.Models.enums;

namespace clinica_veterinaria.Models
{
    public class GestionarHorarios : IGestionar<HorarioVeterinario>
    {
        private readonly ClinicaVeterinariaContext contexto;

        public GestionarHorarios(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public List<HorarioVeterinario> ConsultarTodos()
        {
            return contexto.HorariosVeterinarios.OrderBy(h => h.DiaSemana).ThenBy(h => h.HoraInicio).ToList();
        }

        public HorarioVeterinario? ConsultarId(int id)
        {
            return contexto.HorariosVeterinarios.FirstOrDefault(h => h.IdHorarioVeterinario == id);
        }

        public void Crear(HorarioVeterinario horario)
        {
            ValidarHorario(horario);
            contexto.HorariosVeterinarios.Add(horario);
            contexto.SaveChanges();
        }

        public void Actualizar(HorarioVeterinario horario)
        {
            HorarioVeterinario? existente = ConsultarId(horario.IdHorarioVeterinario);
            if (existente is null || existente.VeterinarioId != horario.VeterinarioId)
            {
                throw new Exception("El horario no existe para este veterinario.");
            }

            if (existente.Activo)
            {
                ValidarHorario(horario);
                ValidarCitasPendientes(existente, horario);
            }
            else
            {
                ValidarHoras(horario);
            }

            existente.DiaSemana = horario.DiaSemana;
            existente.HoraInicio = horario.HoraInicio;
            existente.HoraFin = horario.HoraFin;
            existente.FechaModificacion = DateTime.UtcNow;
            contexto.SaveChanges();
        }

        public void CambiarEstado(int id)
        {
            HorarioVeterinario? horario = ConsultarId(id);
            if (horario is null)
            {
                throw new Exception("El horario no existe.");
            }

            if (horario.Activo)
            {
                ValidarCitasPendientes(horario, null);
            }
            else
            {
                ValidarHorario(horario);
            }

            horario.Activo = !horario.Activo;
            horario.FechaModificacion = DateTime.UtcNow;
            contexto.SaveChanges();
        }

        private void ValidarHoras(HorarioVeterinario horario)
        {
            if (horario.HoraFin <= horario.HoraInicio)
            {
                throw new Exception("La hora final debe ser posterior a la inicial.");
            }
        }

        private void ValidarHorario(HorarioVeterinario horario)
        {
            ValidarHoras(horario);
            if (!contexto.Veterinarios.Any(v => v.IdVeterinario == horario.VeterinarioId && v.Activo))
            {
                throw new Exception("El veterinario debe estar activo.");
            }

            if (contexto.HorariosVeterinarios.Any(h =>
                h.VeterinarioId == horario.VeterinarioId &&
                h.DiaSemana == horario.DiaSemana &&
                h.Activo &&
                h.IdHorarioVeterinario != horario.IdHorarioVeterinario &&
                h.HoraInicio < horario.HoraFin &&
                h.HoraFin > horario.HoraInicio))
            {
                throw new Exception("El horario se cruza con otra franja activa del veterinario.");
            }
        }

        private void ValidarCitasPendientes(HorarioVeterinario actual, HorarioVeterinario? nuevo)
        {
            List<Cita> citas = contexto.Citas.Where(
                c => c.IdVeterinario == actual.VeterinarioId 
                && c.Estado == EstadoCita.Pendiente
                )
                .ToList();

            foreach (Cita cita in citas)
            {
                TimeOnly inicio = TimeOnly.FromDateTime(cita.FechaInicio);
                TimeOnly fin = TimeOnly.FromDateTime(cita.FechaFin);

                if (cita.FechaInicio.DayOfWeek != actual.DiaSemana ||
                    inicio < actual.HoraInicio || fin > actual.HoraFin)
                {
                    continue;
                }

                if (nuevo is null || nuevo.DiaSemana != actual.DiaSemana ||
                    inicio < nuevo.HoraInicio || fin > nuevo.HoraFin)
                {
                    throw new Exception("El cambio dejaría una cita pendiente fuera del horario.");
                }
            }
        }
    }
}