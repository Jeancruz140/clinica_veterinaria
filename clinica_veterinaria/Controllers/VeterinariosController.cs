using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = nameof(RolUsuario.Gerente))]
    public class VeterinariosController : Controller
    {
        private readonly IGestionar<Veterinario> gestionar;

        public VeterinariosController(IGestionar<Veterinario> gestionar)
        {
            this.gestionar = gestionar;
        }

        public IActionResult Index()
        {
            return View(gestionar.ConsultarTodos());
        }

        [HttpGet]
        public IActionResult Veterinarios(int id = 0)
        {
            if (id == 0)
            {
                return View(new Veterinario());
            }

            Veterinario? veterinario = gestionar.ConsultarId(id);
            if (veterinario is null)
            {
                return NotFound();
            }

            return View(veterinario);
        }

        [HttpPost]
        public IActionResult Veterinarios(int id, [Bind("Documento,Nombre,Apellido,Correo,Telefono")] Veterinario veterinario)
        {
            veterinario.IdVeterinario = id;

            if (!ModelState.IsValid)
            {
                return View(veterinario);
            }

            try
            {
                if (id == 0)
                {
                    gestionar.Crear(veterinario);
                }
                else
                {
                    gestionar.Actualizar(veterinario);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(veterinario);
            }
        }

        [HttpPost]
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