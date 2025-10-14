using Microsoft.AspNetCore.Mvc;
using ResidenciaHotelHostal.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ResidenciaHotelHostal.Controllers
{
    public class AuthController : Controller
    {
        private readonly HotelDbContext _context;

        public AuthController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string correo, string password)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Debes ingresar correo y contraseña.";
                return View();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo && u.Password == password);

            if (usuario != null)
            {
                // Guardar datos en sesión
                HttpContext.Session.SetString("UsuarioId", usuario.Id.ToString());
                HttpContext.Session.SetString("UsuarioRol", usuario.Rol);
                HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
                HttpContext.Session.SetString("UsuarioApellido", usuario.Apellido);

                // Redirigir a Home o según rol
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Correo o contraseña incorrectos.";
            return View();
        }

        // GET: Auth/Perfil
        public async Task<IActionResult> Perfil()
        {
            var usuarioId = HttpContext.Session.GetString("UsuarioId");

            if (string.IsNullOrEmpty(usuarioId) || !int.TryParse(usuarioId, out int id))
            {
                return RedirectToAction("Login");
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            // Si es una petición AJAX, retornar la vista parcial
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_PerfilModal", usuario);
            }

            return View(usuario);
        }

        // POST: Auth/Perfil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(Usuario usuario)
        {
            var usuarioId = HttpContext.Session.GetString("UsuarioId");

            if (string.IsNullOrEmpty(usuarioId) || !int.TryParse(usuarioId, out int id))
            {
                return RedirectToAction("Login");
            }

            if (id != usuario.Id)
            {
                return NotFound();
            }

            // Obtener usuario actual de BD
            var usuarioActual = await _context.Usuarios.FindAsync(id);
            if (usuarioActual == null)
            {
                return NotFound();
            }

            // Validación: Correo duplicado
            var correoExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo.ToLower() == usuario.Correo.ToLower() && u.Id != id);
            if (correoExiste)
            {
                ModelState.AddModelError("Correo", "Este correo electrónico ya está registrado");
            }

            // Si no hay errores, actualizar
            if (ModelState.IsValid)
            {
                usuarioActual.Nombre = usuario.Nombre;
                usuarioActual.Apellido = usuario.Apellido;
                usuarioActual.Correo = usuario.Correo;
                usuarioActual.Telefono = usuario.Telefono;
                usuarioActual.Password = usuario.Password;

                try
                {
                    _context.Update(usuarioActual);
                    await _context.SaveChangesAsync();

                    // Actualizar sesión
                    HttpContext.Session.SetString("UsuarioNombre", usuarioActual.Nombre);
                    HttpContext.Session.SetString("UsuarioApellido", usuarioActual.Apellido);

                    TempData["Mensaje"] = "Perfil actualizado correctamente";
                    return RedirectToAction("Perfil");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Error al guardar: " + ex.Message;
                }
            }

            return View(usuario);
        }

        // GET: Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}