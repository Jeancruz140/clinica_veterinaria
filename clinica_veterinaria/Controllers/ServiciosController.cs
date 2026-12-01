using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = nameof(RolUsuario.Gerente) + "," + nameof(RolUsuario.Veterinario))]
    public class ServiciosController : Controller
    {
        private readonly IGestionar<Servicio> gestionar;

        public ServiciosController(IGestionar<Servicio> gestionar)
        {
            this.gestionar = gestionar;
        }

        public IActionResult Index()
        {
            return View(gestionar.ConsultarTodos());
        }

        [HttpGet]
        public IActionResult Servicios(int id = 0)
        {
            if (id == 0)
            {
                return View(new Servicio());
            }

            Servicio? servicio = gestionar.ConsultarId(id);

            if (servicio is null)
            {
                return NotFound();
            }

            return View(servicio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Servicios(int id,[Bind("Nombre,Descripcion,Costo,DuracionHoras")] Servicio servicio)
        {
            servicio.IdServicio = id;

            if (servicio.Costo < 0)
            {
                ModelState.AddModelError(nameof(Servicio.Costo),
                    "El costo no puede ser negativo.");
            }

            if (!ModelState.IsValid)
            {
                return View(servicio);
            }

            try
            {
                if (id == 0)
                {
                    gestionar.Crear(servicio);
                }
                else
                {
                    gestionar.Actualizar(servicio);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(servicio);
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