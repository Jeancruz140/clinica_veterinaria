using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = (nameof(RolUsuario.Gerente) + "," + nameof(RolUsuario.Veterinario) + "," + nameof(RolUsuario.Propietario)))]
    public class CitasController : Controller
    {
        private readonly IGestionarCitas consultar;
        private readonly IOperacionesCitas operaciones;
        private readonly IOperacionesAtencion atenciones;

        public CitasController(IGestionarCitas consultar, IOperacionesCitas operaciones, IOperacionesAtencion atenciones)
        {
            this.consultar = consultar;
            this.operaciones = operaciones;
            this.atenciones = atenciones;
        }

        public IActionResult Index()
        {
            List<Cita> citas = consultar.ConsultarTodos();
            List<Mascota> mascotas = consultar.ConsultarMascotas();

            if (User.IsInRole(nameof(RolUsuario.Veterinario)))
            {
                string? idVeterinario = User.FindFirst("IdVeterinario")?.Value;
                citas = citas.Where(c => c.IdVeterinario.ToString() == idVeterinario).ToList();
            }
            else if (User.IsInRole(nameof(RolUsuario.Propietario)))
            {
                mascotas = mascotas.Where(PuedeConsultarMascota).ToList();

                List<int> idsMascotas = mascotas.Select(m => m.IdMascota).ToList();
                citas = citas.Where(c => idsMascotas.Contains(c.IdMascota)).ToList();
            }

            ViewBag.Mascotas = mascotas.ToDictionary(m => m.IdMascota, m => m.Nombre);
            ViewBag.Veterinarios = consultar.ConsultarVeterinarios()
                .ToDictionary(v => v.IdVeterinario, v => v.Nombre + " " + v.Apellido);
            ViewBag.Servicios = consultar.ConsultarServicios()
                .ToDictionary(s => s.IdServicio, s => s.Nombre);

            return View(citas);
        }

        [HttpGet]
        public IActionResult Citas(int id = 0)
        {
            if (id == 0)
            {
                if (User.IsInRole(nameof(RolUsuario.Veterinario)))
                {
                    return Forbid();
                }
                Cita nueva = new Cita();
                CargarOpciones(nueva);
                return View(nueva);
            }
            Cita? cita = consultar.ConsultarId(id);
            if (cita is null || !PuedeAccederCita(cita))
            {
                return NotFound();
            }
            if (cita.Estado != EstadoCita.Pendiente)
            {
                return RedirectToAction(nameof(Detalle), new { id });
            }
            CargarOpciones(cita);
            return View(cita);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Citas([Bind("IdCita,IdMascota,IdVeterinario,IdServicio,FechaInicio")] Cita cita, string? observacion)
        {
            if (cita.IdCita == 0 && User.IsInRole(nameof(RolUsuario.Veterinario)))
            {
                return Forbid();
            }
            if (cita.IdCita == 0 && User.IsInRole(nameof(RolUsuario.Propietario)))
            {
                Mascota? mascota = consultar.ConsultarMascotas()
                    .Find(m => m.IdMascota == cita.IdMascota);

                if (mascota is null || !PuedeConsultarMascota(mascota))
                {
                    return NotFound();
                }
            }
            if (cita.IdCita != 0)
            {
                Cita? existente = consultar.ConsultarId(cita.IdCita);
                if (existente is null || !PuedeAccederCita(existente))
                {
                    return NotFound();
                }
                if (existente.Estado != EstadoCita.Pendiente)
                {
                    return RedirectToAction(nameof(Detalle), new { id = cita.IdCita });
                }
                cita.IdMascota = existente.IdMascota;
                cita.IdServicio = existente.IdServicio;
                if (User.IsInRole(nameof(RolUsuario.Veterinario)))
                {
                    cita.IdVeterinario = existente.IdVeterinario;
                    ModelState.Remove(nameof(Cita.IdVeterinario));
                }
            }

            if (cita.IdMascota <= 0)
            {
                ModelState.AddModelError(nameof(Cita.IdMascota), "Selecciona una mascota.");
            }
            if (cita.IdVeterinario <= 0)
            {
                ModelState.AddModelError(nameof(Cita.IdVeterinario), "Selecciona un veterinario.");
            }
            if (cita.IdServicio <= 0)
            {
                ModelState.AddModelError(nameof(Cita.IdServicio), "Selecciona un servicio.");
            }
            if (cita.FechaInicio == default)
            {
                ModelState.AddModelError(nameof(Cita.FechaInicio), "Indica la fecha y hora de inicio.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (cita.IdCita == 0)
                    {
                        operaciones.Programar(cita, observacion);
                        return RedirectToAction(nameof(Index));
                    }

                    operaciones.Reprogramar(cita, observacion);
                    return RedirectToAction(nameof(Detalle), new { id = cita.IdCita });
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", e.Message);
                }
            }
            ViewBag.Observacion = observacion;
            CargarOpciones(cita);
            return View(cita);
        }

        public IActionResult Detalle(int id)
        {
            Cita? cita = consultar.ConsultarId(id);
            if (cita is null || !PuedeAccederCita(cita))
            {
                return NotFound();
            }
            ViewBag.SoloDetalle = true;
            ViewBag.Movimientos = consultar.ConsultarMovimientos(id);
            return View(nameof(Citas), cita);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancelar(int id,string? observacion)
        {
            Cita? cita = consultar.ConsultarId(id);
            if (cita is null || !PuedeAccederCita(cita))
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    operaciones.Cancelar(id, observacion);
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", e.Message);
                }
            }
            ViewBag.Observacion = observacion;
            return Detalle(id);
        }

        [HttpGet]
        [Authorize(Roles = nameof(RolUsuario.Veterinario))]
        public IActionResult Atender(int id)
        {
            Cita? cita = consultar.ConsultarId(id);
            if (cita is null || !PuedeAccederCita(cita))
            {
                return NotFound();
            }
            if (cita.Estado != EstadoCita.Pendiente)
            {
                return RedirectToAction(nameof(Detalle), new { id });
            }
            DatosAtencion modelo = new DatosAtencion
            {
                IdCita = cita.IdCita,
                ServiciosSeleccionados = new List<int> { cita.IdServicio }
            };

            return MostrarAtencion(cita, modelo);

        }

        [HttpPost]
        [Authorize(Roles = nameof(RolUsuario.Veterinario))]
        [ValidateAntiForgeryToken]
        public IActionResult Atender(DatosAtencion modelo)
        {
            Cita? cita = consultar.ConsultarId(modelo.IdCita);
            if (cita is null || !PuedeAccederCita(cita))
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    atenciones.Atender(modelo);
                    return RedirectToAction(nameof(Detalle), new { id = modelo.IdCita });
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", e.Message);
                }
            }
            return MostrarAtencion(cita, modelo);
        }

        private IActionResult MostrarAtencion(Cita cita, DatosAtencion modelo)
        {
            ViewData["Atencion"] = modelo;
            ViewBag.ServiciosAtencion = consultar.ConsultarServicios()
                .Where(s => s.Activo)
                .ToList();
            ViewBag.MedicamentosAtencion = consultar.ConsultarMedicamentos();
            return View(nameof(Citas), cita);
        }

        private void CargarOpciones(Cita cita)
        {
            List<Mascota> mascotas = consultar.ConsultarMascotas();
            if (User.IsInRole(nameof(RolUsuario.Propietario)))
            {
                mascotas = mascotas.Where(PuedeConsultarMascota).ToList();
            }
            List<Veterinario> veterinarios = consultar.ConsultarVeterinarios();
            List<Servicio> servicios = consultar.ConsultarServicios();

            ViewBag.Mascotas = new SelectList(
                mascotas.Where(m => m.Activo), "IdMascota", "Nombre");
            List<Veterinario> veterinariosActivos = veterinarios.Where(v => v.Activo).ToList();

            ViewBag.Veterinarios = new SelectList(
                veterinariosActivos.Select(v => new
                {
                    v.IdVeterinario,
                    Nombre= v.Nombre + " " + v.Apellido
                }),
                "IdVeterinario", "Nombre");

            ViewBag.Servicios = new SelectList(
                servicios.Where(s => s.Activo), "IdServicio", "Nombre");
            ViewBag.MascotaNombre = mascotas.Find(m => m.IdMascota == cita.IdMascota)?.Nombre;
            ViewBag.ServicioNombre = servicios.Find(s => s.IdServicio == cita.IdServicio)?.Nombre;
            ViewBag.Horarios = consultar.ConsultarHorarios()
                .Where(h => veterinariosActivos.Any(v => v.IdVeterinario == h.VeterinarioId))
                .ToList();
            ViewBag.NombresVeterinarios = veterinariosActivos
                .ToDictionary(v => v.IdVeterinario, v => v.Nombre + " " + v.Apellido);
        }

        private bool PuedeConsultarMascota(Mascota mascota)
        {
            string? idPropietario = User.FindFirst("IdPropietario")?.Value;
            return mascota.IdPropietario.ToString() == idPropietario;
        }

        private bool PuedeAccederCita(Cita cita)
        {
            if (User.IsInRole(nameof(RolUsuario.Gerente)))
            {
                return true;
            }
            if (User.IsInRole(nameof(RolUsuario.Veterinario)))
            {
                string? idVeterinario = User.FindFirst("IdVeterinario")?.Value;
                return cita.IdVeterinario.ToString() == idVeterinario;
            }
            Mascota? mascota = consultar.ConsultarMascotas()
                .Find(m => m.IdMascota == cita.IdMascota);
            return User.IsInRole(nameof(RolUsuario.Propietario))
                && mascota != null
                && PuedeConsultarMascota(mascota);
        }
    }
}