using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = nameof(RolUsuario.Gerente))]
    public class PropietariosController : Controller
    {
        private readonly IGestionar<Propietario> gestionar;

        public PropietariosController(IGestionar<Propietario> gestionar)
        {
            this.gestionar = gestionar;
        }

        public IActionResult Index(string? busqueda)
        {
            List<Propietario> propietarios = gestionar.ConsultarTodos();
            string? criterio = busqueda?.Trim();
            ViewBag.Busqueda = criterio;

            if (string.IsNullOrEmpty(criterio))
            {
                return View(propietarios);
            }

            List<Propietario> resultados = propietarios.Where(propietario => propietario.Documento.Contains(criterio, StringComparison.OrdinalIgnoreCase)).ToList();
            return View(resultados);
        }

        [HttpGet]
        public IActionResult Propietarios(int id = 0)
        {
            if (id == 0)
            {
                return View(new Propietario());
            }

            Propietario? propietario = gestionar.ConsultarId(id);
            if (propietario is null)
            {
                return NotFound();
            }

            return View(propietario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Propietarios(int id, [Bind("Documento,Nombre,Apellido,Correo,Telefono")] Propietario propietario)
        {
            propietario.IdPropietario = id;

            if (string.IsNullOrWhiteSpace(propietario.Telefono))
            {
                ModelState.AddModelError(nameof(Propietario.Telefono), "El teléfono es obligatorio.");
            }

            if (!ModelState.IsValid)
            {
                return View(propietario);
            }

            try
            {
                if (id == 0)
                {
                    gestionar.Crear(propietario);
                }
                else
                {
                    gestionar.Actualizar(propietario);
                }
            }
            catch (Exception e)
            {
                if (string.IsNullOrWhiteSpace(e.Message))
                {
                    ModelState.AddModelError("", "Ocurrio un error al guardar los datos");

                }
                else
                {
                    ModelState.AddModelError("", e.Message);
                }
                return View(propietario);
            }

            return RedirectToAction(nameof(Index));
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
                if (string.IsNullOrWhiteSpace(e.Message))
                {
                    ModelState.AddModelError("", "Ocurrio un error al guardar los datos");

                }
                else
                {
                    ModelState.AddModelError("", e.Message);
                }
                return View(nameof(Index), gestionar.ConsultarTodos());
            }
        }
    }
}
