using clinica_veterinaria.Data;

namespace clinica_veterinaria.Models
{
    public class GestionarInformes : IGestionarInformes
    {
        private readonly ClinicaVeterinariaContext contexto;

        public GestionarInformes(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Cita> ConsultarCitas(DatosInforme parametros)
        {
            List<Cita> citas = contexto.Citas.ToList();

            if (parametros.FechaInicial.HasValue)
            {
                DateTime inicio = parametros.FechaInicial.Value.ToDateTime(TimeOnly.MinValue);
                citas = citas.Where(c => c.FechaInicio >= inicio).ToList();
            }
            if (parametros.FechaFinal.HasValue)
            {
                DateTime fin = parametros.FechaFinal.Value.ToDateTime(TimeOnly.MaxValue);
                citas = citas.Where(c => c.FechaInicio <= fin).ToList();
            }
            if (parametros.Estado.HasValue)
            {
                citas = citas.Where(c => c.Estado == parametros.Estado.Value).ToList();
            }
            if (parametros.IdServicio.HasValue)
            {
                citas = citas.Where(c => c.IdServicio == parametros.IdServicio.Value).ToList();
            }
            if (parametros.IdVeterinario.HasValue)
            {
                citas = citas.Where(c => c.IdVeterinario == parametros.IdVeterinario.Value).ToList();
            }

            return citas.OrderBy(c => c.FechaInicio).ToList();
        }

        public List<DatosServicioPrestado> ConsultarServiciosPrestados(DateOnly? fechaInicial, DateOnly? fechaFinal)
        {
            List<Atencion> atenciones = contexto.Atenciones.ToList();
            List<int> idsAtenciones = new List<int>();

            foreach (Atencion atencion in atenciones)
            {
                DateOnly fechaAtencion = DateOnly.FromDateTime(atencion.FechaAtencion);

                if (fechaInicial.HasValue && fechaAtencion < fechaInicial.Value)
                {
                    continue;
                }

                if (fechaFinal.HasValue && fechaAtencion > fechaFinal.Value)
                {
                    continue;
                }

                idsAtenciones.Add(atencion.IdAtencion);
            }

            List<AtencionServicio> detalles = contexto.AtencionesServicios
                .Where(detalle => idsAtenciones.Contains(detalle.IdAtencion))
                .ToList();

            List<Servicio> servicios = contexto.Servicios.OrderBy(servicio => servicio.Nombre).ToList();
            List<DatosServicioPrestado> resultado = new List<DatosServicioPrestado>();

            foreach (Servicio servicio in servicios)
            {
                DatosServicioPrestado resumen = new DatosServicioPrestado();
                resumen.NombreServicio = servicio.Nombre;

                foreach (AtencionServicio detalle in detalles)
                {
                    if (detalle.IdServicio == servicio.IdServicio)
                    {
                        resumen.Cantidad++;
                        resumen.Total += detalle.Costo;
                    }
                }

                if (resumen.Cantidad > 0)
                {
                    resultado.Add(resumen);
                }
            }

            return resultado;
        }

        public List<DatosDemandaVeterinario> ConsultarDemandaVeterinarios(List<Cita> citas)
        {
            List<Veterinario> veterinarios = contexto.Veterinarios.ToList();
            List<DatosDemandaVeterinario> resultado = new List<DatosDemandaVeterinario>();

            foreach (Veterinario veterinario in veterinarios)
            {
                int cantidadCitas = 0;
                foreach (Cita cita in citas)
                {
                    if (cita.IdVeterinario == veterinario.IdVeterinario)
                    {
                        cantidadCitas++;
                    }
                }

                if (cantidadCitas > 0)
                {
                    DatosDemandaVeterinario resumen = new DatosDemandaVeterinario();
                    resumen.NombreVeterinario = $"{veterinario.Nombre} {veterinario.Apellido}";
                    resumen.CantidadCitas = cantidadCitas;
                    resultado.Add(resumen);
                }
            }

            return resultado.OrderByDescending(resumen => resumen.CantidadCitas)
                .ThenBy(resumen => resumen.NombreVeterinario)
                .ToList();
        }

        public List<DatosDemandaHorario> ConsultarDemandaHorarios(List<Cita> citas)
        {
            int[] citasPorHora = new int[24];
            List<DatosDemandaHorario> resultado = new List<DatosDemandaHorario>();

            foreach (Cita cita in citas)
            {
                int hora = cita.FechaInicio.Hour;
                citasPorHora[hora]++;
            }

            for (int hora = 0; hora < citasPorHora.Length; hora++)
            {
                if (citasPorHora[hora] > 0)
                {
                    DatosDemandaHorario resumen = new DatosDemandaHorario();
                    resumen.HoraInicio = hora;
                    resumen.CantidadCitas = citasPorHora[hora];
                    resultado.Add(resumen);
                }
            }

            return resultado.OrderByDescending(resumen => resumen.CantidadCitas)
                .ThenBy(resumen => resumen.HoraInicio)
                .ToList();
        }
    }
}



