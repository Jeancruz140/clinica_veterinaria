using System.Data;
using clinica_veterinaria.Data;
using clinica_veterinaria.Models.enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace clinica_veterinaria.Models
{
    public class OperacionesAtencion : IOperacionesAtencion
    {
        private readonly ClinicaVeterinariaContext contexto;

        public OperacionesAtencion(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public void Atender(DatosAtencion modelo)
        {
            using var transaccion = contexto.Database.BeginTransaction(IsolationLevel.Serializable);

            // selecciona cita para atender debe esar pendiente
            Cita? cita = contexto.Citas.Find(modelo.IdCita);
            if (cita is null || cita.Estado != EstadoCita.Pendiente)
            {
                throw new Exception("Solo puedes atender una cita pendiente.");
            }

            // registra atencion y detalle de la cita (receta, remision y servicios)
            Atencion atencion = RegistrarAtencion(cita.IdCita, modelo);
            contexto.SaveChanges();
            
            int idAtencion = atencion.IdAtencion;
            RegistrarReceta(idAtencion, modelo);
            RegistrarRemision(idAtencion, modelo);
            RegistrarServicios(idAtencion, modelo);

            // registra que la cita fue atendida y guarda la auditoria
            cita.Estado = EstadoCita.Atendida;
            cita.FechaModificacion = DateTime.UtcNow;
            RegistrarMovimiento(cita);

            contexto.SaveChanges();
            transaccion.Commit();
        }

        private Atencion RegistrarAtencion(int IdCita, DatosAtencion modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.Observaciones) ||
                string.IsNullOrWhiteSpace(modelo.Diagnostico)
               )
            {
                throw new Exception("Completa los datos de la atención.");
            }

            Atencion atencion = new Atencion
            {
                IdCita = IdCita,
                FechaAtencion = DateTime.Now,
                Observaciones = modelo.Observaciones.Trim(),
                Diagnostico = modelo.Diagnostico?.Trim(),
                Tratamiento = modelo.Tratamiento?.Trim()
            };
            contexto.Atenciones.Add(atencion);
            return atencion;
        }

        private void RegistrarServicios(int idAtencion, DatosAtencion modelo)
        {
            // selecciona el servicio para atender
            List<int> idsServicios = modelo.ServiciosSeleccionados.Distinct().ToList();
            if (idsServicios.Count == 0)
            {
                throw new Exception("Selecciona al menos un servicio prestado.");
            }
            List<Servicio> servicios = contexto.Servicios
                .Where(s => s.Activo && idsServicios.Contains(s.IdServicio))
                .ToList();
            if (servicios.Count != idsServicios.Count)
            {
                throw new Exception("hay servicios inactivos");
            }

            foreach (Servicio servicio in servicios)
            {
                AtencionServicio detalleAtencion = new AtencionServicio
                {
                    IdAtencion = idAtencion,
                    IdServicio = servicio.IdServicio,
                    Costo = servicio.Costo
                };
                contexto.AtencionesServicios.Add(detalleAtencion);
            }
        }

        private void RegistrarReceta(int idAtencion, DatosAtencion modelo)
        {
            if (!modelo.IdMedicamento.HasValue && 
                string.IsNullOrWhiteSpace(modelo.Dosis) && 
                string.IsNullOrWhiteSpace(modelo.Indicaciones) &&
                string.IsNullOrWhiteSpace(modelo.Frecuencia) && 
                string.IsNullOrWhiteSpace(modelo.Duracion)
                )
            {
                return; // No se registrará receta si no hay datos
            }
            if (!modelo.IdMedicamento.HasValue ||
                string.IsNullOrWhiteSpace(modelo.Dosis) ||
                string.IsNullOrWhiteSpace(modelo.Indicaciones) ||
                string.IsNullOrWhiteSpace(modelo.Frecuencia) ||
                string.IsNullOrWhiteSpace(modelo.Duracion)
                )
            {
                throw new Exception("Completa los datos de la receta.");
            }

            int idMedicamento = modelo.IdMedicamento.Value;
            if (!contexto.Medicamentos.Any(m => m.IdMedicamento == idMedicamento && m.Activo))
            {
                throw new Exception("El medicamento seleccionado no esta activo.");
            }

            contexto.Receta.Add(new Receta
            {
                IdAtencion = idAtencion,
                IdMedicamento = idMedicamento,
                Dosis = modelo.Dosis.Trim(),
                Frecuencia = modelo.Frecuencia.Trim(),
                Duracion = modelo.Duracion.Trim(),
                Indicaciones = modelo.Indicaciones?.Trim()
            });
        }

        private void RegistrarRemision(int idAtencion, DatosAtencion modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.ClinicaDestino) &&
                string.IsNullOrWhiteSpace(modelo.MotivoRemision)
                )
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(modelo.ClinicaDestino) ||
                string.IsNullOrWhiteSpace(modelo.MotivoRemision)
                )
            {
                throw new Exception("Completa todos los datos de la remisión.");
            }

            contexto.Remision.Add(new Remision
            {
                IdAtencion = idAtencion,
                ClinicaDestino = modelo.ClinicaDestino.Trim(),
                Observaciones = modelo.MotivoRemision.Trim()
            });
        }

        private void RegistrarMovimiento(Cita cita)
        {
            contexto.MovimientosCitas.Add(new MovimientoCita
            {
                IdCita = cita.IdCita,
                TipoMovimiento = TipoMovimientoCita.Atencion,
                FechaInicioNueva = cita.FechaInicio,
                FechaFinNueva = cita.FechaFin,
                VeterinarioNuevoId = cita.IdVeterinario
            });
        }
           
    }
}