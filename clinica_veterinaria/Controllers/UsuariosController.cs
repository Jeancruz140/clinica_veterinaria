using clinica_veterinaria.Data;
using clinica_veterinaria.Models;
using clinica_veterinaria.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace clinica_veterinaria.Controllers
{
    [Authorize(Roles = nameof(RolUsuario.Administrador))]
    public class UsuariosController : Controller
    {
        private readonly ClinicaVeterinariaContext contexto;
        private readonly PasswordHasher<Usuario> passwordHasher;

        public UsuariosController(ClinicaVeterinariaContext contexto, PasswordHasher<Usuario> passwordHasher)
        {
            this.contexto = contexto;
            this.passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Usuario());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear([Bind("Nombre,Apellido,Correo,Telefono,Contraseña,Rol,IdPropietario,IdVeterinario")] Usuario usuario)
        {
            usuario.Correo = usuario.Correo?.Trim();

            if (string.IsNullOrWhiteSpace(usuario.Correo) || string.IsNullOrWhiteSpace(usuario.Contraseña))
            {
                ModelState.AddModelError(nameof(Usuario.Correo), "Escribe el correo y contraseña de la cuenta.");
            }
            else if (contexto.Usuarios.Any(u => u.Correo == usuario.Correo))
            {
                ModelState.AddModelError(nameof(Usuario.Correo), "Ya existe una cuenta con ese correo.");
            }
            if (!TieneVinculoValido(usuario))
            {
                ModelState.AddModelError(nameof(Usuario.Rol), "Selecciona un rol y su vínculo correspondiente.");
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            usuario.Contraseña = passwordHasher.HashPassword(usuario, usuario.Contraseña);
            contexto.Usuarios.Add(usuario);
            contexto.SaveChanges();

            TempData["Mensaje"] = "Cuenta creada correctamente.";
            return RedirectToAction(nameof(Crear));
        }

        private bool TieneVinculoValido(Usuario usuario)
        {
            switch (usuario.Rol)
            {
                case RolUsuario.Administrador:
                case RolUsuario.Gerente:
                    return usuario.IdPropietario == null && usuario.IdVeterinario == null;

                case RolUsuario.Veterinario:
                    return usuario.IdPropietario == null &&
                        contexto.Veterinarios.Any(v => v.IdVeterinario == usuario.IdVeterinario && v.Activo);

                case RolUsuario.Propietario:
                    return usuario.IdVeterinario == null &&
                        contexto.Propietarios.Any(p => p.IdPropietario == usuario.IdPropietario && p.Activo);
                default:
                    return false;
            }
        }
    }
}
