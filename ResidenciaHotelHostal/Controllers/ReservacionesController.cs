using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResidenciaHotelHostal.Models;
using ResidenciaHotelHostal.Services;



namespace ResidenciaHotelHostal.Controllers
{
    public class ReservacionesController : Controller
    {
        private readonly HotelDbContext _context;
        private readonly ReservacionService _reservacionService;


        public ReservacionesController(HotelDbContext context, ReservacionService reservacionService)
        {
            _context = context;
            _reservacionService = reservacionService; 
        }

        public IActionResult Calendario()
        {
            return View();
        }




        // GET: Obtener eventos para FullCalendar
 
        [HttpGet]
        public async Task<IActionResult> ObtenerEventosCalendario(DateTime start, DateTime end)
        {
            var reservaciones = await _context.Reservaciones
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                .Where(r => r.FechaEntrada < end && r.FechaSalida > start)
                .Where(r => r.Estado != "Cancelada")
                .ToListAsync();

            var eventos = reservaciones.Select(r => new
            {
                id = r.Id,
                title = $"{r.Huesped.Nombre} {r.Huesped.Apellido} - {r.CantidadPersonas} pers.",
                start = r.FechaEntrada.ToString("yyyy-MM-dd"),
                end = r.FechaSalida.ToString("yyyy-MM-dd"),
                resourceId = r.HabitacionId,
                backgroundColor = _reservacionService.ObtenerColorPorEstado(r.Estado),
                borderColor = _reservacionService.ObtenerColorPorEstado(r.Estado),
                extendedProps = new
                {
                    huespedNombre = $"{r.Huesped.Nombre} {r.Huesped.Apellido}",
                    telefono = r.Huesped.Telefono,
                    correo = r.Huesped.Correo,
                    estado = r.Estado,
                    personas = r.CantidadPersonas,
                    habitacion = r.Habitacion.Numero,
                    habitacionId = r.HabitacionId  // AGREGAR ESTO
                }
            });

            return Json(eventos);
        }





        // GET: Obtener habitaciones como recursos para FullCalendar
        [HttpGet]
        public async Task<IActionResult> ObtenerRecursosHabitaciones()
        {
            var habitaciones = await _context.Habitaciones
                .Where(h => h.Estado != "Inactiva")
                .OrderBy(h => h.Numero)
                .ToListAsync();

            var recursos = habitaciones.Select(h => new
            {
                id = h.Id,
                title = $"Hab. {h.Numero} - {h.Tipo}"
            });

            return Json(recursos);
        }

        // GET: Buscar disponibilidad
        [HttpGet]
        public async Task<IActionResult> BuscarDisponibilidad(
            DateTime fechaEntrada,
            DateTime fechaSalida,
            string? tipo = null,
            int? capacidad = null)
        {
            if (fechaEntrada >= fechaSalida)
            {
                return Json(new { success = false, mensaje = "La fecha de salida debe ser posterior a la de entrada" });
            }

            if (fechaEntrada < DateTime.Now.Date)
            {
                return Json(new { success = false, mensaje = "No se pueden hacer reservaciones en fechas pasadas" });
            }

            var habitacionesDisponibles = await _reservacionService.ObtenerHabitacionesDisponibles(
                fechaEntrada,
                fechaSalida,
                tipo,
                capacidad);

            var resultado = habitacionesDisponibles.Select(h => new
            {
                id = h.Id,
                numero = h.Numero,
                tipo = h.Tipo,
                capacidad = h.Capacidad,
                precio = h.Precio,
                descripcion = h.Descripcion
            });

            return Json(new { success = true, habitaciones = resultado });
        }

        // POST: Crear reservación con validación
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearConValidacion([Bind("HuespedId,HabitacionId,FechaReserva,FechaEntrada,FechaSalida,CantidadPersonas,Estado")] Reservacion reservacion)
        {
            // AGREGAR: Obtener el primer usuario disponible (temporal para pruebas)
            var primerUsuario = await _context.Usuarios.FirstOrDefaultAsync();
            if (primerUsuario == null)
            {
                ModelState.AddModelError("", "No hay usuarios en el sistema");
                ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "Id", "Numero", reservacion.HabitacionId);
                ViewData["HuespedId"] = new SelectList(
                    _context.Huespedes.Select(h => new { h.Id, NombreCompleto = h.Nombre + " " + h.Apellido }),
                    "Id", "NombreCompleto", reservacion.HuespedId);
                return View("Create", reservacion);
            }

            reservacion.UsuarioId = primerUsuario.Id; // Asignar usuario automáticamente

            // Validar disponibilidad
            var disponible = await _reservacionService.VerificarDisponibilidad(
                reservacion.HabitacionId,
                reservacion.FechaEntrada,
                reservacion.FechaSalida);

            if (!disponible)
            {
                ModelState.AddModelError("", "La habitación no está disponible en las fechas seleccionadas");
                ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "Id", "Numero", reservacion.HabitacionId);
                ViewData["HuespedId"] = new SelectList(
                    _context.Huespedes.Select(h => new { h.Id, NombreCompleto = h.Nombre + " " + h.Apellido }),
                    "Id", "NombreCompleto", reservacion.HuespedId);
                return View("Create", reservacion);
            }

            // Validar capacidad
            //var habitacion = await _context.Habitaciones.FindAsync(reservacion.HabitacionId);
            //if (habitacion != null && reservacion.CantidadPersonas > habitacion.Capacidad)
            //{
            //    ModelState.AddModelError("CantidadPersonas", $"La habitación solo tiene capacidad para {habitacion.Capacidad} personas");
            //    ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "Id", "Numero", reservacion.HabitacionId);
            //    ViewData["HuespedId"] = new SelectList(
            //        _context.Huespedes.Select(h => new { h.Id, NombreCompleto = h.Nombre + " " + h.Apellido }),
            //        "Id", "NombreCompleto", reservacion.HuespedId);
            //    return View("Create", reservacion);
            //}

            if (ModelState.IsValid)
            {
                reservacion.CreadoEn = DateTime.Now;
                reservacion.FechaReserva = DateTime.Now; // Establecer fecha de reserva
                _context.Add(reservacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Calendario));
            }

            ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "Id", "Numero", reservacion.HabitacionId);
            ViewData["HuespedId"] = new SelectList(
                _context.Huespedes.Select(h => new { h.Id, NombreCompleto = h.Nombre + " " + h.Apellido }),
                "Id", "NombreCompleto", reservacion.HuespedId);
            return View("Create", reservacion);
        }
        // POST: Cambiar estado de reservación
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> CambiarEstado([FromBody] CambiarEstadoRequest request)
        {
            try
            {
                var reservacion = await _context.Reservaciones.FindAsync(request.Id);
                if (reservacion == null)
                {
                    return Json(new { success = false, mensaje = "Reservación no encontrada" });
                }

                // Validaciones según el estado
                if (request.NuevoEstado == "CheckIn" && reservacion.FechaEntrada > DateTime.Now.Date)
                {
                    return Json(new { success = false, mensaje = "No se puede hacer check-in antes de la fecha de entrada" });
                }

                if (request.NuevoEstado == "Completada" && reservacion.Estado != "CheckIn")
                {
                    return Json(new { success = false, mensaje = "Solo se puede completar una reservación con check-in realizado" });
                }

                reservacion.Estado = request.NuevoEstado;
                await _context.SaveChangesAsync();

                return Json(new { success = true, mensaje = "Estado actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        // Clase para recibir el request
        public class CambiarEstadoRequest
        {
            public int Id { get; set; }
            public string NuevoEstado { get; set; } = string.Empty;
        }





        // GET: Reservaciones
        public async Task<IActionResult> Index()
        {
            var hotelDbContext = _context.Reservaciones.Include(r => r.Habitacion).Include(r => r.Huesped).Include(r => r.Usuario);
            return View(await hotelDbContext.ToListAsync());
        }

        // GET: Reservaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacion = await _context.Reservaciones
                .Include(r => r.Habitacion)
                .Include(r => r.Huesped)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservacion == null)
            {
                return NotFound();
            }

            return View(reservacion);
        }

        // GET: Reservaciones/Create


        public IActionResult Create()
        {
            var model = new Reservacion
            {
                FechaReserva = DateTime.Now,
                FechaEntrada = DateTime.Now.Date,
                Estado = "Confirmada"
            };



            // CAMBIAR: Solo mostrar habitaciones con estado "Disponible"
            ViewData["HabitacionId"] = new SelectList(
                _context.Habitaciones
                    .Where(h => h.Estado == "Disponible")  // SOLO DISPONIBLES
                    .Select(h => new {
                        h.Id,
                        Descripcion = "Hab. " + h.Numero + " - " + h.Tipo + " (Cap: " + h.Capacidad + " pers.) - $" + h.Precio + "/noche"
                    })
                    .OrderBy(h => h.Descripcion)
                    .ToList(),
                "Id",
                "Descripcion"
            );

            return View(model);
        }
        // POST: Reservaciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,HuespedId,HabitacionId,UsuarioId,FechaReserva,FechaEntrada,FechaSalida,CantidadPersonas,Estado,CreadoEn")] Reservacion reservacion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservacion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HabitacionId"] = new SelectList(_context.Habitaciones, "Id", "Id", reservacion.HabitacionId);
            ViewData["HuespedId"] = new SelectList(_context.Huespedes, "Id", "Id", reservacion.HuespedId);
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Id", reservacion.UsuarioId);
            return View(reservacion);
        }

        // GET: Reservaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacion = await _context.Reservaciones
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservacion == null)
            {
                return NotFound();
            }

            ViewBag.HabitacionId = new SelectList(
                _context.Habitaciones
                    .Where(h => h.Estado != "Inactiva")
                    .Select(h => new {
                        h.Id,
                        Descripcion = "Hab. " + h.Numero + " - " + h.Tipo + " (Cap: " + h.Capacidad + " pers.)"
                    })
                    .OrderBy(h => h.Descripcion)
                    .ToList(),
                "Id",
                "Descripcion",
                reservacion.HabitacionId
            );

            ViewBag.HuespedId = new SelectList(
                _context.Huespedes
                    .Select(h => new { h.Id, NombreCompleto = h.Nombre + " " + h.Apellido })
                    .ToList(),
                "Id", "NombreCompleto", reservacion.HuespedId);

            ViewBag.UsuarioId = new SelectList(_context.Usuarios, "Id", "Nombre", reservacion.UsuarioId);

            return View(reservacion);
        }

        // POST: Reservaciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // ACTUALIZA tu método Edit existente para incluir validación:
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,HuespedId,HabitacionId,UsuarioId,FechaReserva,FechaEntrada,FechaSalida,CantidadPersonas,Estado,CreadoEn")] Reservacion reservacion)
        {
            if (id != reservacion.Id)
            {
                return NotFound();
            }

            // Validar que UsuarioId no sea 0
            if (reservacion.UsuarioId == 0)
            {
                ModelState.AddModelError("UsuarioId", "Debe seleccionar un usuario responsable");
            }

            // Validar disponibilidad (excluyendo la reservación actual)
            var disponible = await _reservacionService.VerificarDisponibilidad(
                reservacion.HabitacionId,
                reservacion.FechaEntrada,
                reservacion.FechaSalida,
                reservacion.Id); // Excluir esta reservación

            if (!disponible)
            {
                ModelState.AddModelError("", "La habitación no está disponible en las fechas seleccionadas");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservacion);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservacionExists(reservacion.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Recargar los selects si hay error
            ViewBag.HabitacionId = new SelectList(
                _context.Habitaciones
                    .Where(h => h.Estado != "Inactiva")
                    .Select(h => new {
                        h.Id,
                        Descripcion = "Hab. " + h.Numero + " - " + h.Tipo + " (Cap: " + h.Capacidad + " pers.)"
                    })
                    .OrderBy(h => h.Descripcion)
                    .ToList(),
                "Id",
                "Descripcion",
                reservacion.HabitacionId
            );

            ViewBag.HuespedId = new SelectList(
                _context.Huespedes
                    .Select(h => new { h.Id, NombreCompleto = h.Nombre + " " + h.Apellido })
                    .ToList(),
                "Id", "NombreCompleto", reservacion.HuespedId);

            ViewBag.UsuarioId = new SelectList(_context.Usuarios, "Id", "Nombre", reservacion.UsuarioId);

            return View(reservacion);
        }
        // GET: Reservaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacion = await _context.Reservaciones
                .Include(r => r.Habitacion)
                .Include(r => r.Huesped)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (reservacion == null)
            {
                return NotFound();
            }

            // Si es una petición AJAX, devolver solo el contenido del modal
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(reservacion);
            }

            return View(reservacion);
        }

        // POST: Reservaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservacion = await _context.Reservaciones.FindAsync(id);
            if (reservacion != null)
            {
                _context.Reservaciones.Remove(reservacion);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }




        private bool ReservacionExists(int id)
        {
            return _context.Reservaciones.Any(e => e.Id == id);
        }


        // GET: Obtener tipos de habitación únicos
        [HttpGet]
        public async Task<IActionResult> ObtenerTiposHabitacion()
        {
            var tipos = await _context.Habitaciones
                .Where(h => !string.IsNullOrEmpty(h.Tipo))
                .Select(h => h.Tipo)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();

            return Json(tipos);
        }




        // POST: Crear huésped desde modal (retorna JSON)
        // Reemplaza el método CrearHuespedRapido en tu ReservacionesController.cs

        // POST: Crear huésped desde modal (retorna JSON)
        [HttpPost]
        public async Task<IActionResult> CrearHuespedRapido([FromBody] Huesped huesped)
        {
            try
            {
                // Validaciones básicas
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

                // Validar formato del teléfono (+52 1234567890)
                if (!System.Text.RegularExpressions.Regex.IsMatch(huesped.Telefono, @"^\+\d{1,3}\s\d{10}$"))
                {
                    return Json(new { success = false, mensaje = "El teléfono debe tener el formato: +52 1234567890" });
                }

                // NUEVA VALIDACIÓN: Verificar que no exista un huésped con el mismo nombre, apellido y teléfono
                if (await _context.Huespedes.AnyAsync(h =>
                    h.Nombre == huesped.Nombre &&
                    h.Apellido == huesped.Apellido &&
                    h.Telefono == huesped.Telefono))
                {
                    return Json(new { success = false, mensaje = "Ya existe un huésped con el mismo nombre, apellido y teléfono" });
                }

                // Asegurar que los campos vacíos sean string.Empty en lugar de null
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
                    h.Correo.ToLower().Contains(termino)  // Quitar el null check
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
                    correo = string.IsNullOrEmpty(h.Correo) ? "Sin correo" : h.Correo  // Ajuste aquí
                })
                .Take(50)
                .ToListAsync();

            return Json(huespedes);
        }





        // GET: Obtener disponibilidad de una habitación específica
        [HttpGet]
        public async Task<IActionResult> ObtenerDisponibilidadHabitacion(int habitacionId, int mes, int anio)
        {
            try
            {
                // Calcular rango del mes
                var primerDia = new DateTime(anio, mes, 1);
                var ultimoDia = primerDia.AddMonths(1).AddDays(-1);

                // Obtener todas las reservaciones activas de esta habitación en el mes
                var reservaciones = await _context.Reservaciones
                    .Where(r => r.HabitacionId == habitacionId)
                    .Where(r => r.Estado == "Confirmada" || r.Estado == "Pendiente" || r.Estado == "CheckIn")
                    .Where(r => r.FechaEntrada <= ultimoDia && r.FechaSalida >= primerDia)
                    .Select(r => new
                    {
                        fechaEntrada = r.FechaEntrada,
                        fechaSalida = r.FechaSalida,
                        estado = r.Estado
                    })
                    .ToListAsync();

                // Crear array de días ocupados
                var diasOcupados = new List<string>();

                foreach (var reserva in reservaciones)
                {
                    var inicio = reserva.fechaEntrada > primerDia ? reserva.fechaEntrada : primerDia;
                    var fin = reserva.fechaSalida < ultimoDia ? reserva.fechaSalida : ultimoDia;

                    for (var dia = inicio.Date; dia < fin.Date; dia = dia.AddDays(1))
                    {
                        if (dia >= primerDia && dia <= ultimoDia)
                        {
                            diasOcupados.Add(dia.ToString("yyyy-MM-dd"));
                        }
                    }
                }

                return Json(new
                {
                    success = true,
                    diasOcupados = diasOcupados.Distinct().ToList()
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }



        // GET: Obtener precio de habitación
        [HttpGet]
        public async Task<IActionResult> ObtenerPrecioHabitacion(int habitacionId)
        {
            try
            {
                var habitacion = await _context.Habitaciones.FindAsync(habitacionId);

                if (habitacion == null)
                {
                    return Json(new { success = false, mensaje = "Habitación no encontrada" });
                }

                return Json(new
                {
                    success = true,
                    precio = habitacion.Precio
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = ex.Message });
            }
        }




        // Agregar al final de la clase, antes de la llave de cierre











        // Agregar estos métodos al ReservacionesController existente

        // POST: Check-In rápido desde calendario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckInRapido([FromBody] CheckInRapidoRequest request)
        {
            try
            {
                var reservacion = await _context.Reservaciones
                    .Include(r => r.CheckInOut)
                    .Include(r => r.Habitacion)
                    .FirstOrDefaultAsync(r => r.Id == request.Id);

                if (reservacion == null)
                {
                    return Json(new { success = false, mensaje = "Reservación no encontrada" });
                }

                if (reservacion.Estado == "CheckIn")
                {
                    return Json(new { success = false, mensaje = "Esta reservación ya tiene check-in realizado" });
                }

                if (reservacion.FechaEntrada > DateTime.Now.Date)
                {
                    return Json(new
                    {
                        success = false,
                        mensaje = "No se puede hacer check-in antes de la fecha de entrada programada"
                    });
                }

                // Crear o actualizar CheckInOut
                if (reservacion.CheckInOut == null)
                {
                    reservacion.CheckInOut = new CheckInOut
                    {
                        ReservacionId = reservacion.Id,
                        FechaCheckIn = DateTime.Now
                    };
                    _context.CheckInOuts.Add(reservacion.CheckInOut);
                }
                else
                {
                    reservacion.CheckInOut.FechaCheckIn = DateTime.Now;
                }

                // Cambiar estado de la reservación
                reservacion.Estado = "CheckIn";

                // Cambiar estado de la habitación
                if (reservacion.Habitacion != null)
                {
                    reservacion.Habitacion.Estado = "Ocupada";
                }

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    mensaje = "Check-in realizado exitosamente",
                    nuevoEstado = "CheckIn"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        // POST: Check-Out rápido desde calendario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOutRapido([FromBody] CheckOutRapidoRequest request)
        {
            try
            {
                var reservacion = await _context.Reservaciones
                    .Include(r => r.CheckInOut)
                    .Include(r => r.Habitacion)
                    .FirstOrDefaultAsync(r => r.Id == request.Id);

                if (reservacion == null)
                {
                    return Json(new { success = false, mensaje = "Reservación no encontrada" });
                }

                if (reservacion.Estado != "CheckIn")
                {
                    return Json(new
                    {
                        success = false,
                        mensaje = "Solo se puede hacer check-out de reservaciones con check-in realizado"
                    });
                }

                if (reservacion.CheckInOut == null)
                {
                    return Json(new { success = false, mensaje = "No se encontró registro de check-in" });
                }

                // Actualizar CheckInOut
                reservacion.CheckInOut.FechaCheckOut = DateTime.Now;

                // Cambiar estado de la reservación
                reservacion.Estado = "Completada";

                // Liberar la habitación
                if (reservacion.Habitacion != null)
                {
                    reservacion.Habitacion.Estado = "Disponible";
                }

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    mensaje = "Check-out realizado exitosamente. La habitación está disponible nuevamente.",
                    nuevoEstado = "Completada"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        // Clases para los requests
        public class CheckInRapidoRequest
        {
            public int Id { get; set; }
        }

        public class CheckOutRapidoRequest
        {
            public int Id { get; set; }
        }


    }
}
