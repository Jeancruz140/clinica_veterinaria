using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = (nameof(RolUsuario.Gerente) + "," + nameof(RolUsuario.Veterinario)))]
    public class MedicamentosController : Controller
    {
        private readonly IGestionar<Medicamento> gestionar;

        public MedicamentosController(IGestionar<Medicamento> gestionar)
        {
            this.gestionar = gestionar;
        }

        public IActionResult Index()
        {
            return View(gestionar.ConsultarTodos());
        }

        [HttpGet]
        public IActionResult Medicamentos(int id = 0)
        {
            if (id == 0)
            {
                return View(new Medicamento());
            }

            Medicamento? medicamento = gestionar.ConsultarId(id);

            if (medicamento is null)
            {
                return NotFound();
            }

            return View(medicamento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Medicamentos(int id, [Bind("Nombre,Presentacion,Concentracion")] Medicamento medicamento)
        {
            medicamento.IdMedicamento = id;

            if (string.IsNullOrWhiteSpace(medicamento.Nombre))
            {
                ModelState.AddModelError(nameof(Medicamento.Nombre), "El nombre es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(medicamento.Presentacion))
            {
                ModelState.AddModelError(nameof(Medicamento.Presentacion), "La presentación es obligatoria.");
            }

            if (!ModelState.IsValid)
            {
                return View(medicamento);
            }

            try
            {
                if (id == 0)
                {
                    gestionar.Crear(medicamento);
                }
                else
                {
                    gestionar.Actualizar(medicamento);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(medicamento);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id)
        {
            try
            {
                gestionar.CambiarEstado(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(nameof(Index), gestionar.ConsultarTodos());
            }
        }
    }
}