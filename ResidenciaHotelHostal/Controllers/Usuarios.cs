using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResidenciaHotelHostal.Models;

namespace ResidenciaHotelHostal.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly HotelDbContext _context;

        public UsuariosController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.Usuarios.ToListAsync());
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Apellido,Correo,Telefono,Password,Rol,CreadoEn")] Usuario usuario)
        {
            // Validación: La contraseña es obligatoria en la creación
            if (string.IsNullOrWhiteSpace(usuario.Password))
            {
                ModelState.AddModelError("Password", "La contraseña es obligatoria");
            }

            // Validación: Correo duplicado
            var correoExistente = await _context.Usuarios
                .AnyAsync(u => u.Correo.ToLower() == usuario.Correo.ToLower());
            if (correoExistente)
            {
                ModelState.AddModelError("Correo", "Este correo electrónico ya está registrado");
            }

            // Validación: Nombre y apellido duplicados
            var usuarioExistente = await _context.Usuarios
                .AnyAsync(u => u.Nombre.ToLower() == usuario.Nombre.ToLower()
                    && u.Apellido.ToLower() == usuario.Apellido.ToLower());
            if (usuarioExistente)
            {
                ModelState.AddModelError("Nombre", "Un usuario con este nombre y apellido ya existe");
            }

            if (ModelState.IsValid)
            {
                usuario.CreadoEn = DateTime.Now;
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            ViewBag.Roles = new SelectList(new[] { "Admin", "Recepcionista", "Supervisor de Inventario" }, usuario.Rol);

            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Correo,Telefono,Password,Rol,CreadoEn")] Usuario usuario)
        {
            if (id != usuario.Id)
            {
                return NotFound();
            }

            // Obtener el usuario existente
            var usuarioExistente = await _context.Usuarios.FindAsync(id);
            if (usuarioExistente == null)
            {
                return NotFound();
            }

            // Si la contraseña está vacía, mantener la contraseña anterior
            if (string.IsNullOrWhiteSpace(usuario.Password))
            {
                usuario.Password = usuarioExistente.Password;
                ModelState.Remove("Password");
            }

            // Validación: Correo duplicado (excluyendo el usuario actual)
            var correoExistenteDuplicado = await _context.Usuarios
                .AnyAsync(u => u.Correo.ToLower() == usuario.Correo.ToLower() && u.Id != usuario.Id);
            if (correoExistenteDuplicado)
            {
                ModelState.AddModelError("Correo", "Este correo electrónico ya está registrado");
            }

            // Validación: Nombre y apellido duplicados (excluyendo el usuario actual)
            var usuarioDuplicado = await _context.Usuarios
                .AnyAsync(u => u.Nombre.ToLower() == usuario.Nombre.ToLower()
                    && u.Apellido.ToLower() == usuario.Apellido.ToLower()
                    && u.Id != usuario.Id);
            if (usuarioDuplicado)
            {
                ModelState.AddModelError("Nombre", "Un usuario con este nombre y apellido ya existe");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = new SelectList(new[] { "Admin", "Recepcionista", "Supervisor de Inventario" }, usuario.Rol);
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.Id == id);

            if (usuario == null)
            {
                return NotFound();
            }

            // Si es una petición AJAX, devolver solo el contenido del modal
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(usuario);
            }

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }




        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}