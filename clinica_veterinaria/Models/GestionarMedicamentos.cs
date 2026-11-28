using clinica_veterinaria.Data;

namespace clinica_veterinaria.Models
{
    public class GestionarMedicamentos : IGestionar<Medicamento>
    {
        private readonly ClinicaVeterinariaContext contexto;

        public GestionarMedicamentos(ClinicaVeterinariaContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Medicamento> ConsultarTodos()
        {
            return contexto.Medicamentos.ToList();
        }

        public Medicamento? ConsultarId(int id)
        {
            return contexto.Medicamentos.FirstOrDefault(m => m.IdMedicamento == id);
        }

        public void Crear(Medicamento medicamento)
        {
            medicamento.Nombre = medicamento.Nombre.Trim();
            medicamento.Presentacion = medicamento.Presentacion.Trim();
            medicamento.Concentracion = medicamento.Concentracion?.Trim();

            contexto.Medicamentos.Add(medicamento);
            contexto.SaveChanges();
        }

        public void Actualizar(Medicamento medicamento)
        {
            Medicamento? existente = ConsultarId(medicamento.IdMedicamento);

            if (existente is null)
            {
                throw new Exception("El medicamento no existe.");
            }

            existente.Nombre = medicamento.Nombre.Trim();
            existente.Presentacion = medicamento.Presentacion.Trim();
            existente.Concentracion = medicamento.Concentracion?.Trim();
            existente.FechaModificacion = DateTime.UtcNow;

            contexto.SaveChanges();
        }

        public void CambiarEstado(int id)
        {
            Medicamento? medicamento = ConsultarId(id);

            if (medicamento is null)
            {
                throw new Exception("El medicamento no existe.");
            }

            medicamento.Activo = !medicamento.Activo;
            medicamento.FechaModificacion = DateTime.UtcNow;

            contexto.SaveChanges();
        }
    }
}