using clinica_veterinaria.Data;
using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace clinica_veterinaria.Controllers
{
    public class AccesoController : Controller
    {
        private readonly ClinicaVeterinariaContext contexto;
        private readonly PasswordHasher<Usuario> passwordHasher;

        public AccesoController(ClinicaVeterinariaContext contexto, PasswordHasher<Usuario> passwordHasher)
        {
            this.contexto = contexto;
            this.passwordHasher = passwordHasher;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string correo, string contraseña)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contraseña))
            {
                ModelState.AddModelError(string.Empty, "Correo y contraseña son obligatorios.");
                return View();
            }
            Usuario? usuario = contexto.Usuarios.FirstOrDefault(u => u.Correo == correo && u.Activo);
            if (usuario == null || usuario.Correo == null)
            {
                ModelState.AddModelError(string.Empty, "Usuario no encontrado.");
                return View();
            }
            PasswordVerificationResult resultado = passwordHasher.VerifyHashedPassword(usuario, usuario.Contraseña, contraseña);
            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Contraseña incorrecta.");
                return View();
            }

            if (usuario.Rol == RolUsuario.SinAsignar)
            {
                ModelState.AddModelError("", "La cuenta todavía no tiene un rol asignado.");
                return View();
            }

            // datos del usuario sin contraseña
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.Rol.ToString())
            };            

            if (usuario.Rol == RolUsuario.Veterinario)
            {
                if (!usuario.IdVeterinario.HasValue)
                {
                    ModelState.AddModelError("", "La cuenta no tiene un veterinario asociado.");
                    return View();
                }
                claims.Add(new Claim("IdVeterinario", usuario.IdVeterinario.Value.ToString()));
            }
            if (usuario.Rol == RolUsuario.Propietario)
            {
                if (!usuario.IdPropietario.HasValue)
                {
                    ModelState.AddModelError("", "La cuenta no tiene un propietario asociado.");
                    return View();
                }
                claims.Add(new Claim("IdPropietario", usuario.IdPropietario.Value.ToString()));
            }

            ClaimsIdentity identidadUsuario = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidadUsuario)
            );

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Salir()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

    }
}
