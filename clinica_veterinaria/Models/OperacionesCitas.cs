using System.Data;
using clinica_veterinaria.Data;
using clinica_veterinaria.Models.enums;
using Microsoft.EntityFrameworkCore;

namespace clinica_veterinaria.Models
{
    public class OperacionesCitas : IOperacionesCitas
    {
        private readonly ClinicaVeterinariaContext contexto;

        public OperacionesCitas(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public void Programar(Cita cita, string? observacion)
        {
            using var transaccion = contexto.Database.BeginTransaction(IsolationLevel.Serializable);

            Cita nuevaCita = new Cita();

            nuevaCita.IdMascota = cita.IdMascota,
                nuevaCita.IdVeterinario = cita.IdVeterinario,
                nuevaCita.IdServicio = cita.IdServicio,
                nuevaCita.FechaInicio = cita.FechaInicio
            

            nuevaCita.FechaFin = ValidarDisponibilidad(
                nuevaCita.IdMascota, nuevaCita.IdVeterinario, nuevaCita.IdServicio, nuevaCita.FechaInicio, 0);

            contexto.Citas.Add(nuevaCita);
            contexto.SaveChanges();

            RegistrarMovimiento(nuevaCita, TipoMovimientoCita.Creacion, observacion);
            contexto.SaveChanges();

            transaccion.Commit();
        }

        public void Reprogramar(Cita cita, string? observacion)
        {
            using var transaccion = contexto.Database.BeginTransaction(IsolationLevel.Serializable);

            Cita existente = ObtenerPendiente(cita.IdCita);
            DateTime inicioAnterior = existente.FechaInicio;
            DateTime finAnterior = existente.FechaFin;
            int veterinarioAnterior = existente.IdVeterinario;

            DateTime fechaFin = ValidarDisponibilidad(
                existente.IdMascota, cita.IdVeterinario, existente.IdServicio,
                cita.FechaInicio, existente.IdCita);

            existente.IdVeterinario = cita.IdVeterinario;
            existente.FechaInicio = cita.FechaInicio;
            existente.FechaFin = fechaFin;
            existente.FechaModificacion = DateTime.UtcNow;

            RegistrarMovimiento(existente, TipoMovimientoCita.Reprogramacion, observacion,
                inicioAnterior, finAnterior, veterinarioAnterior);

            contexto.SaveChanges();
            transaccion.Commit();
        }

        public void Cancelar(int id, string? observacion)
        {
            using var transaccion = contexto.Database.BeginTransaction(IsolationLevel.Serializable);

            Cita cita = ObtenerPendiente(id);
            cita.Estado = EstadoCita.Cancelada;
            cita.FechaModificacion = DateTime.UtcNow;

            RegistrarMovimiento(cita, TipoMovimientoCita.Cancelacion, observacion,
                cita.FechaInicio, cita.FechaFin, cita.IdVeterinario);

            contexto.SaveChanges();
            transaccion.Commit();
        }

        private Cita ObtenerPendiente(int id)
        {
            Cita cita = contexto.Citas.Find(id);

            if (cita is null || cita.Estado != EstadoCita.Pendiente)
            {
                throw new InvalidOperationException("La cita debe existir y estar pendiente.");
            }

            return cita;
        }

        private DateTime ValidarDisponibilidad(
            int idMascota, int idVeterinario, int idServicio, DateTime inicio, int idCita)
        {
            if (inicio <= DateTime.Now)
            {
                throw new InvalidOperationException("Selecciona una fecha y hora futura.");
            }
            
            Mascota? mascota = contexto.Mascotas.Find(idMascota);
            if (mascota is null || !mascota.Activo)
            {
                throw new InvalidOperationException("Selecciona una mascota activa.");
            }
            if (!contexto.Propietarios.Any(p => p.IdPropietario == mascota.IdPropietario && p.Activo))
            {
                throw new InvalidOperationException("El propietario de la mascota debe estar activo.");
            }
            if (!contexto.Veterinarios.Any(v => v.IdVeterinario == idVeterinario && v.Activo))
            {
                throw new InvalidOperationException("Selecciona un veterinario activo.");
            }

            Servicio? servicio = contexto.Servicios.Find(idServicio);
            if (servicio is null || !servicio.Activo ||
                servicio.DuracionHoras < 1 || servicio.DuracionHoras > 3)
            {
                throw new InvalidOperationException("Selecciona un servicio activo con duración válida.");
            }

            DateTime fin = inicio.AddHours(servicio.DuracionHoras);
            DayOfWeek dia = inicio.DayOfWeek;
            DateTime horaInicio = TimeOnly.FromDateTime(inicio);
            DateTime horaFin = TimeOnly.FromDateTime(fin);

            if (inicio.Date != fin.Date || !contexto.HorariosVeterinarios.Any(h =>
                h.VeterinarioId == idVeterinario && h.Activo && h.DiaSemana == dia &&
                h.HoraInicio <= horaInicio && h.HoraFin >= horaFin))
            {
                throw new InvalidOperationException(
                    "La cita debe caber dentro de una franja activa del veterinario.");
            }
            if (contexto.Citas.Any(c =>
                c.IdCita != idCita &&
                c.Estado != EstadoCita.Cancelada &&
                (c.IdVeterinario == idVeterinario || c.IdMascota == idMascota) &&
                c.FechaInicio < fin && c.FechaFin > inicio))
            {
                throw new InvalidOperationException(
                    "La mascota o el veterinario ya tienen una cita en ese horario.");
            }

            return fin;
        }

        private void RegistrarMovimiento(
            Cita cita, TipoMovimientoCita tipo, string? observacion,
            DateTime? inicioAnterior = null, DateTime? finAnterior = null,
            int? veterinarioAnterior = null)
        {
            contexto.MovimientosCitas.Add(new MovimientoCita
            {
                IdCita = cita.IdCita,
                TipoMovimiento = tipo,
                FechaInicioAnterior = inicioAnterior,
                FechaFinAnterior = finAnterior,
                VeterinarioAnteriorId = veterinarioAnterior,
                FechaInicioNueva = cita.FechaInicio,
                FechaFinNueva = cita.FechaFin,
                VeterinarioNuevoId = cita.IdVeterinario,
                Observacion = observacion?.Trim()
            });
        }
    }
}