using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = nameof(RolUsuario.Gerente) + "," + nameof(RolUsuario.Veterinario))]
    public class HorariosController: Controller
    {
        private readonly IGestionar<HorarioVeterinario> gestionar;
        private readonly IGestionar<Veterinario> veterinarios;

        public HorariosController(
            IGestionar<HorarioVeterinario> gestionar,
            IGestionar<Veterinario> veterinarios)
        {
            this.gestionar = gestionar;
            this.veterinarios = veterinarios;
        }

        public IActionResult Index(int veterinarioId)
        {
            if (!CargarVeterinario(veterinarioId))
            {
                return NotFound();
            }

            return View(ConsultarHorarios(veterinarioId));
        }

        [HttpGet]
        public IActionResult Horarios(int veterinarioId, int id = 0)
        {
            if (!CargarVeterinario(veterinarioId))
            {
                return NotFound();
            }

            if (id == 0)
            {
                return View(new HorarioVeterinario { VeterinarioId = veterinarioId });
            }

            HorarioVeterinario? horario = gestionar.ConsultarId(id);

            if (horario is null || horario.VeterinarioId != veterinarioId)
            {
                return NotFound();
            }

            return View(horario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Horarios(
            int id,
            [Bind("VeterinarioId,DiaSemana,HoraInicio,HoraFin")] HorarioVeterinario horario)
        {
            horario.IdHorarioVeterinario = id;
            if (id != 0)
            {
                HorarioVeterinario? existente = gestionar.ConsultarId(id);

                if (existente is null || existente.VeterinarioId != horario.VeterinarioId)
                {
                    return NotFound();
                }
            }

            if (!CargarVeterinario(horario.VeterinarioId))
            {
                return NotFound();
            }

            if (!Enum.IsDefined(horario.DiaSemana))
            {
                ModelState.AddModelError(nameof(HorarioVeterinario.DiaSemana), "Selecciona un día válido.");
            }

            if (!ModelState.IsValid)
            {
                return View(horario);
            }

            try
            {
                if (id == 0)
                {
                    gestionar.Crear(horario);
                }
                else
                {
                    gestionar.Actualizar(horario);
                }

                return RedirectToAction(nameof(Index), new { veterinarioId = horario.VeterinarioId });
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(horario);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id)
        {
            HorarioVeterinario? horario = gestionar.ConsultarId(id);

            if (horario is null || !CargarVeterinario(horario.VeterinarioId))
            {
                return NotFound();
            }

            try
            {
                gestionar.CambiarEstado(id);
                return RedirectToAction(nameof(Index), new { veterinarioId = horario.VeterinarioId });
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(nameof(Index), ConsultarHorarios(horario.VeterinarioId));
            }
        }

        private bool CargarVeterinario(int id)
        {
            if (User.IsInRole(nameof(RolUsuario.Veterinario)))
            {
                string? idVeterinario = User.FindFirst("IdVeterinario")?.Value;

                if (id.ToString() != idVeterinario)
                {
                    return false;
                }
            }
            Veterinario? veterinario = veterinarios.ConsultarId(id);

            if (veterinario is null)
            {
                return false;
            }

            ViewBag.VeterinarioId = veterinario.IdVeterinario;
            ViewBag.VeterinarioNombre = $"{veterinario.Nombre} {veterinario.Apellido}";
            return true;
        }

        private List<HorarioVeterinario> ConsultarHorarios(int veterinarioId)
        {
            return gestionar.ConsultarTodos()
                .Where(h => h.VeterinarioId == veterinarioId)
                .ToList();
        }
    }
}
