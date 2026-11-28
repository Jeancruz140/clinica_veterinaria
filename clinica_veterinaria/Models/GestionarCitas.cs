using clinica_veterinaria.Data;

namespace clinica_veterinaria.Models
{
    public class GestionarCitas : IGestionarCitas
    {
        private readonly ClinicaVeterinariaContext contexto;

        public GestionarCitas(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Cita> ConsultarTodos()
        {
            return contexto.Citas.OrderBy(c => c.FechaInicio).ToList();
        }

        public Cita? ConsultarId(int id)
        {
            return contexto.Citas.Find(id);
        }

        public List<Mascota> ConsultarMascotas()
        {
            return contexto.Mascotas.OrderBy(m => m.Nombre).ToList();
        }

        public List<Veterinario> ConsultarVeterinarios()
        {
            return contexto.Veterinarios.OrderBy(v => v.Nombre).ToList();
        }

        public List<Servicio> ConsultarServicios()
        {
            return contexto.Servicios.OrderBy(s => s.Nombre).ToList();
        }

        public List<HorarioVeterinario> ConsultarHorarios()
        {
            return contexto.HorariosVeterinarios
                .Where(h => h.Activo).OrderBy(h => h.DiaSemana)
                .ThenBy(h => h.HoraInicio).ToList();
        }

        public List<MovimientoCita> ConsultarMovimientos(int id)
        {
            return contexto.MovimientosCitas
                .Where(m => m.IdCita == id).OrderBy(m => m.IdMovimientoCita)
                .ToList();
        }
        public List<Medicamento> ConsultarMedicamentos()
        {
            return contexto.Medicamentos.Where(m => m.Activo).OrderBy(m => m.Nombre)
                .ToList();
        }
    }
}