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
    public class HuespedsController : Controller
    {
        private readonly HotelDbContext _context;

        public HuespedsController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Huespeds
        public async Task<IActionResult> Index()
        {
            return View(await _context.Huespedes.ToListAsync());
        }

        // GET: Huespeds/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var huesped = await _context.Huespedes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (huesped == null)
            {
                return NotFound();
            }

            return View(huesped);
        }

        // GET: Huespeds/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Huespeds/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Apellido,Correo,Telefono,Direccion")] Huesped huesped)
        {
            // Validar que no exista un huésped con el mismo nombre, apellido y teléfono
            if (await _context.Huespedes.AnyAsync(h =>
                h.Nombre == huesped.Nombre &&
                h.Apellido == huesped.Apellido &&
                h.Telefono == huesped.Telefono))
            {
                ModelState.AddModelError("", "Ya existe un huésped con el mismo nombre, apellido y teléfono");
            }

            if (ModelState.IsValid)
            {
                // Asegurar que Correo y Direccion no sean null
                huesped.Correo = huesped.Correo ?? string.Empty;
                huesped.Direccion = huesped.Direccion ?? string.Empty;
                huesped.CreadoEn = DateTime.Now;

                _context.Add(huesped);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(huesped);
        }

        // GET: Huespeds/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var huesped = await _context.Huespedes.FindAsync(id);
            if (huesped == null)
            {
                return NotFound();
            }
            return View(huesped);
        }

        // POST: Huespeds/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Correo,Telefono,Direccion,CreadoEn")] Huesped huesped)
        {
            if (id != huesped.Id)
            {
                return NotFound();
            }

            // Validar que no exista otro huésped con el mismo nombre, apellido y teléfono (excepto el actual)
            if (await _context.Huespedes.AnyAsync(h =>
                h.Nombre == huesped.Nombre &&
                h.Apellido == huesped.Apellido &&
                h.Telefono == huesped.Telefono &&
                h.Id != huesped.Id))
            {
                ModelState.AddModelError("", "Ya existe un huésped con el mismo nombre, apellido y teléfono");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Asegurar que Correo y Direccion no sean null
                    huesped.Correo = huesped.Correo ?? string.Empty;
                    huesped.Direccion = huesped.Direccion ?? string.Empty;

                    _context.Update(huesped);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HuespedExists(huesped.Id))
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
            return View(huesped);
        }

        // GET: Huespeds/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var huesped = await _context.Huespedes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (huesped == null)
            {
                return NotFound();
            }

            // Si es una petición AJAX, devolver solo el contenido del modal
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(huesped);
            }

            return View(huesped);
        }

        // POST: Huespeds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var huesped = await _context.Huespedes.FindAsync(id);
            if (huesped != null)
            {
                _context.Huespedes.Remove(huesped);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HuespedExists(int id)
        {
            return _context.Huespedes.Any(e => e.Id == id);
        }

        // GET: Buscar huéspedes (para el modal)
        [HttpGet]
        public async Task<IActionResult> BuscarHuespedes(string termino)
        {
            var query = _context.Huespedes.AsQueryable();

            if (!string.IsNullOrEmpty(termino))
            {
                termino = termino.ToLower();
                query = query.Where(h =>
                    h.Nombre.ToLower().Contains(termino) ||
                    h.Apellido.ToLower().Contains(termino) ||
                    h.Telefono.Contains(termino) ||
                    (h.Correo != null && h.Correo.ToLower().Contains(termino))
                );
            }

            var huespedes = await query
                .OrderBy(h => h.Nombre)
                .ThenBy(h => h.Apellido)
                .Select(h => new
                {
                    id = h.Id,
                    nombre = h.Nombre,
                    apellido = h.Apellido,
                    nombreCompleto = h.Nombre + " " + h.Apellido,
                    telefono = h.Telefono,
                    correo = string.IsNullOrEmpty(h.Correo) ? "Sin correo" : h.Correo
                })
                .Take(50)
                .ToListAsync();

            return Json(huespedes);
        }

        // POST: Crear huésped desde modal (retorna JSON)
        [HttpPost]
        public async Task<IActionResult> CrearHuespedRapido([FromBody] Huesped huesped)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(huesped.Nombre))
                {
                    return Json(new { success = false, mensaje = "El nombre es obligatorio" });
                }

                if (string.IsNullOrWhiteSpace(huesped.Apellido))
                {
                    return Json(new { success = false, mensaje = "El apellido es obligatorio" });
                }

                if (string.IsNullOrWhiteSpace(huesped.Telefono))
                {
                    return Json(new { success = false, mensaje = "El teléfono es obligatorio" });
                }

                // Validar que no exista un huésped duplicado
                if (await _context.Huespedes.AnyAsync(h =>
                    h.Nombre == huesped.Nombre &&
                    h.Apellido == huesped.Apellido &&
                    h.Telefono == huesped.Telefono))
                {
                    return Json(new { success = false, mensaje = "Ya existe un huésped con el mismo nombre, apellido y teléfono" });
                }

                // Asegurar que Correo y Direccion no sean null
                huesped.Correo = huesped.Correo ?? string.Empty;
                huesped.Direccion = huesped.Direccion ?? string.Empty;
                huesped.CreadoEn = DateTime.Now;

                _context.Add(huesped);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    mensaje = "Huésped creado correctamente",
                    huesped = new
                    {
                        id = huesped.Id,
                        nombre = huesped.Nombre,
                        apellido = huesped.Apellido,
                        nombreCompleto = $"{huesped.Nombre} {huesped.Apellido}",
                        telefono = huesped.Telefono,
                        correo = string.IsNullOrEmpty(huesped.Correo) ? "Sin correo" : huesped.Correo
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = $"Error al crear huésped: {ex.Message}" });
            }
        }
    }
}