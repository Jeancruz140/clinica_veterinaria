using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = nameof(RolUsuario.Gerente) + "," + nameof(RolUsuario.Veterinario) + "," + nameof(RolUsuario.Propietario))]
    public class MascotasController : Controller
    {
        private readonly IGestionar<Mascota> gestionar;
        private readonly IConsultar<Propietario> propietarios;
        private readonly IConsultarHistoria historiaClinica;
        private readonly IGestionarCitas citas;

        public MascotasController(
            IGestionar<Mascota> gestionar, 
            IConsultar<Propietario> propietarios,
            IConsultarHistoria historia, 
            IGestionarCitas citas
            )
        {
            this.gestionar = gestionar;
            this.propietarios = propietarios;
            this.historiaClinica = historia;
            this.citas = citas;
        }

        public IActionResult Index()
        {
            return View(ConsultarMascotasVisibles());
        }

        [HttpGet]
        [Authorize(Roles = nameof(RolUsuario.Gerente))]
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
        [Authorize(Roles = nameof(RolUsuario.Gerente))]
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
        [Authorize(Roles = nameof(RolUsuario.Gerente))]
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
            List<Mascota> mascotas = ConsultarMascotasVisibles();
            Mascota? mascota = mascotas.Find(m => m.IdMascota == id);
            if (mascota is null)
            {
                return NotFound();
            }
            ViewBag.HistoriaClinica = historiaClinica.ConsultaHistoriaClinica(mascota);
            return View(nameof(Index), mascotas);
        }

        private List<Mascota> ConsultarMascotasVisibles()
        {
            List<Mascota> mascotas = gestionar.ConsultarTodos();

            if (User.IsInRole(nameof(RolUsuario.Gerente)))
            {
                return mascotas;
            }
            if (User.IsInRole(nameof(RolUsuario.Propietario)))
            {
                string? idPropietario = User.FindFirst("IdPropietario")?.Value;

                return mascotas.Where(m => m.IdPropietario.ToString() == idPropietario)
                    .ToList();
            }
            if (User.IsInRole(nameof(RolUsuario.Veterinario)))
            {
                string? idVeterinario = User.FindFirst("IdVeterinario")?.Value;

                List<int> idsMascotas = citas.ConsultarTodos()
                    .Where(c => c.IdVeterinario.ToString() == idVeterinario)
                    .Select(c => c.IdMascota)
                    .ToList();

                return mascotas.Where(m => idsMascotas.Contains(m.IdMascota)).ToList();
            }

            return new List<Mascota>();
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