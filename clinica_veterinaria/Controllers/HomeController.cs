using clinica_veterinaria.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace clinica_veterinaria.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGestionarInformes gestionarInformes;
        private readonly IGenerarPdf generarPdf;

        public HomeController(IGestionarInformes gestionarInformes, IGenerarPdf generarPdf)
        {
            this.gestionarInformes = gestionarInformes;
            this.generarPdf = generarPdf;
        }

        [HttpGet]
        public IActionResult Index(DatosInforme informe)
        {
            if (informe.FechaInicial.HasValue &&
                informe.FechaFinal.HasValue &&
                informe.FechaInicial.Value > informe.FechaFinal.Value)
            {
                ModelState.AddModelError("", "La fecha inicial debe ser anterior o igual a la fecha final.");
            }

            if (ModelState.IsValid)
            {
                informe.Citas = gestionarInformes.ConsultarCitas(informe);
                informe.ServiciosPrestados = gestionarInformes.ConsultarServiciosPrestados(informe.FechaInicial, informe.FechaFinal);
                informe.DemandaVeterinarios = gestionarInformes.ConsultarDemandaVeterinarios(informe.Citas);
                informe.DemandaHorarios = gestionarInformes.ConsultarDemandaHorarios(informe.Citas);
            }

            return View(nameof(Index), informe);
        }

        [HttpGet]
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
            byte[] archivo = generarPdf.GenerarInformeCitas(citas);
            string nombre = $"InformeCitas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            return File(archivo, "application/pdf", nombre);
        }
    }
}

