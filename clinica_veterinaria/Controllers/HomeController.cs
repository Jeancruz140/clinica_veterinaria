using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace clinica_veterinaria.Controllers
{

    [Authorize]
    public class HomeController : Controller
    {
        private readonly IGestionarInformes gestionarInformes;
        private readonly IGenerarPdf generarPdf;
        private readonly IConsultar<Mascota> consultarMascotas;
        private readonly IConsultar<Veterinario> consultarVeterinarios;
        private readonly IGestionar<Servicio> consultarServicios;

        public HomeController(
            IGestionarInformes gestionarInformes,
            IGenerarPdf generarPdf,
            IConsultar<Mascota> consultarMascotas,
            IConsultar<Veterinario> consultarVeterinarios,
            IGestionar<Servicio> consultarServicios
         )
        {
            this.gestionarInformes = gestionarInformes;
            this.generarPdf = generarPdf;
            this.consultarMascotas = consultarMascotas;
            this.consultarVeterinarios = consultarVeterinarios;
            this.consultarServicios = consultarServicios;
        }

        [HttpGet]
        public IActionResult Index(DatosInforme informe)
        {
            if (User.IsInRole(nameof(RolUsuario.Administrador)))
            {
                return RedirectToAction("Crear", "Usuarios");
            }

            if (User.IsInRole(nameof(RolUsuario.Veterinario)) ||
                User.IsInRole(nameof(RolUsuario.Propietario)))
            {
                return RedirectToAction("Index", "Citas");
            }

            if (!User.IsInRole(nameof(RolUsuario.Gerente)))
            {
                return Forbid();
            }
            if (informe.FechaInicial.HasValue &&
                informe.FechaFinal.HasValue &&
                informe.FechaInicial.Value > informe.FechaFinal.Value)
            {
                ModelState.AddModelError("", "La fecha inicial debe ser anterior o igual a la fecha final.");
            }

            if (ModelState.IsValid)
            {
                informe.Citas = gestionarInformes.ConsultarCitas(informe);
                informe.NombresServicios = consultarServicios.ConsultarTodos()
                    .ToDictionary(servicio => servicio.IdServicio, servicio => servicio.Nombre);

                informe.NombresVeterinarios = consultarVeterinarios.ConsultarTodos()
                    .ToDictionary(veterinario => veterinario.IdVeterinario,
                        veterinario => $"{veterinario.Nombre} {veterinario.Apellido}");
                informe.ServiciosPrestados = gestionarInformes.ConsultarServiciosPrestados(informe.FechaInicial, informe.FechaFinal);
                informe.DemandaVeterinarios = gestionarInformes.ConsultarDemandaVeterinarios(informe.Citas);
                informe.DemandaHorarios = gestionarInformes.ConsultarDemandaHorarios(informe.Citas);
            }

            return View(nameof(Index), informe);
        }

        [HttpGet]
        [Authorize(Roles = nameof(RolUsuario.Gerente))]
        public IActionResult DescargarPdf(DatosInforme informe)
        {
            if (!ModelState.IsValid ||
                (informe.FechaInicial.HasValue &&
                 informe.FechaFinal.HasValue &&
                 informe.FechaInicial.Value > informe.FechaFinal.Value))
            {
                return Index(informe);
            }

            List<Cita> citas = gestionarInformes.ConsultarCitas(informe);
            List<Mascota> mascotas = consultarMascotas.ConsultarTodos();
            List<Veterinario> veterinarios = consultarVeterinarios.ConsultarTodos();
            byte[] archivo = generarPdf.GenerarInformeCitas(citas, mascotas, veterinarios);
            string nombre = $"InformeCitas_{DateTime.Now:yyyyMMdd}.pdf";

            return File(archivo, "application/pdf", nombre);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }
    }
}

