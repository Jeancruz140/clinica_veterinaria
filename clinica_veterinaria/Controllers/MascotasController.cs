using clinica_veterinaria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace clinica_veterinaria.Controllers
{
    public class MascotasController : Controller
    {
        private readonly IGestionar<Mascota> gestionar;
        private readonly IConsultar<Propietario> propietarios;
        private readonly IConsultarHistoria historiaClinica;

        public MascotasController(
            IGestionar<Mascota> gestionar, 
            IConsultar<Propietario> propietarios,
            IConsultarHistoria historia
            )
        {
            this.gestionar = gestionar;
            this.propietarios = propietarios;
            this.historiaClinica = historia;
        }

        public IActionResult Index()
        {
            return View(gestionar.ConsultarTodos());
        }

        [HttpGet]
        public IActionResult Mascotas(int id = 0)
        {
            if (id == 0)
            {
                CargarPropietarios(0);
                return View(new Mascota());
            }

            Mascota? mascota = gestionar.ConsultarId(id);
            if (mascota is null)
            {
                return NotFound();
            }

            CargarPropietarios(mascota.IdPropietario);
            return View(mascota);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Mascotas(int id, [Bind("IdPropietario,Nombre,Especie,Raza,FechaNacimiento")] Mascota mascota)
        {
            mascota.IdMascota = id;
            if (mascota.IdPropietario <= 0)
            {
                ModelState.AddModelError(nameof(Mascota.IdPropietario), "Selecciona un propietario.");
            }

            if (string.IsNullOrWhiteSpace(mascota.Nombre))
            {
                ModelState.AddModelError(nameof(Mascota.Nombre), "El nombre es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(mascota.Especie))
            {
                ModelState.AddModelError(nameof(Mascota.Especie), "La especie es obligatoria.");
            }

            if (mascota.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(nameof(Mascota.FechaNacimiento), "La fecha de nacimiento no puede ser futura.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (id == 0)
                    {
                        gestionar.Crear(mascota);
                    }
                    else
                    {
                        gestionar.Actualizar(mascota);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", e.Message);
                }
            }

            int idPropietarioActual = 0;

            if (id > 0)
            {
                Mascota? mascotaActual = gestionar.ConsultarId(id);

                if (mascotaActual is not null)
                {
                    idPropietarioActual = mascotaActual.IdPropietario;
                }
            }

            CargarPropietarios(idPropietarioActual);
            return View(mascota);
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
                if (string.IsNullOrWhiteSpace(e.Message))
                {
                    ModelState.AddModelError("", "Ocurrió un error al cambiar el estado.");
                }
                else
                {
                    ModelState.AddModelError("", e.Message);
                }

                return View(nameof(Index), gestionar.ConsultarTodos());
            }
        }

        [HttpGet]
        public IActionResult HistoriaClinica(int id)
        {
            Mascota? mascota = gestionar.ConsultarId(id);
            if (mascota is null)
            {
                return NotFound();
            }
            ViewBag.HistoriaClinica = historiaClinica.ConsultaHistoriaClinica(mascota);
            return View(nameof(Index), gestionar.ConsultarTodos());
        }
        private void CargarPropietarios(int idPropietarioActual)
        {
            ViewBag.Propietarios = propietarios.ConsultarTodos()
                .Where(p => p.Activo || p.IdPropietario == idPropietarioActual)
                .Select(p => new SelectListItem
                {
                    Value = p.IdPropietario.ToString(),
                    Text = $"{p.Nombre} {p.Apellido}"
                })
                .ToList();
        }
    }
}