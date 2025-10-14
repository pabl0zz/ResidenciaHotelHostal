using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResidenciaHotelHostal.Models;

namespace ResidenciaHotelHostal.Controllers
{
    public class CheckInOutController : Controller
    {
        private readonly HotelDbContext _context;

        public CheckInOutController(HotelDbContext context)
        {
            _context = context;
        }

        // GET: Vista principal de Check-In/Out
        public async Task<IActionResult> Index()
        {
            var reservacionesActivas = await _context.Reservaciones
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                .Include(r => r.CheckInOut)
                .Where(r => r.Estado == "Confirmada" || r.Estado == "CheckIn")
                .OrderBy(r => r.FechaEntrada)
                .ToListAsync();

            return View(reservacionesActivas);
        }

        // GET: Modal de Check-In
        [HttpGet]
        public async Task<IActionResult> ObtenerDetallesCheckIn(int reservacionId)
        {
            var reservacion = await _context.Reservaciones
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                .Include(r => r.CheckInOut)
                .FirstOrDefaultAsync(r => r.Id == reservacionId);

            if (reservacion == null)
            {
                return Json(new { success = false, mensaje = "Reservación no encontrada" });
            }

            // Validar que la fecha de entrada sea hoy o anterior
            if (reservacion.FechaEntrada > DateTime.Now.Date)
            {
                return Json(new
                {
                    success = false,
                    mensaje = "No se puede hacer check-in antes de la fecha de entrada programada"
                });
            }

            if (reservacion.Estado == "CheckIn")
            {
                return Json(new
                {
                    success = false,
                    mensaje = "Esta reservación ya tiene check-in realizado"
                });
            }

            var detalles = new
            {
                reservacionId = reservacion.Id,
                huesped = $"{reservacion.Huesped.Nombre} {reservacion.Huesped.Apellido}",
                telefono = reservacion.Huesped.Telefono,
                habitacion = $"Habitación {reservacion.Habitacion.Numero} - {reservacion.Habitacion.Tipo}",
                fechaEntrada = reservacion.FechaEntrada.ToString("dd/MM/yyyy"),
                fechaSalida = reservacion.FechaSalida.ToString("dd/MM/yyyy"),
                cantidadPersonas = reservacion.CantidadPersonas,
                noches = (reservacion.FechaSalida - reservacion.FechaEntrada).Days
            };

            return Json(new { success = true, datos = detalles });
        }

        // POST: Realizar Check-In
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RealizarCheckIn([FromBody] CheckInRequest request)
        {
            try
            {
                var reservacion = await _context.Reservaciones
                    .Include(r => r.CheckInOut)
                    .FirstOrDefaultAsync(r => r.Id == request.ReservacionId);

                if (reservacion == null)
                {
                    return Json(new { success = false, mensaje = "Reservación no encontrada" });
                }

                if (reservacion.Estado == "CheckIn")
                {
                    return Json(new { success = false, mensaje = "Esta reservación ya tiene check-in realizado" });
                }

                // Crear o actualizar CheckInOut
                if (reservacion.CheckInOut == null)
                {
                    reservacion.CheckInOut = new CheckInOut
                    {
                        ReservacionId = reservacion.Id,
                        FechaCheckIn = DateTime.Now,
                        Observaciones = request.Observaciones
                    };
                    _context.CheckInOuts.Add(reservacion.CheckInOut);
                }
                else
                {
                    reservacion.CheckInOut.FechaCheckIn = DateTime.Now;
                    reservacion.CheckInOut.Observaciones = request.Observaciones;
                }

                // Cambiar estado de la reservación
                reservacion.Estado = "CheckIn";

                // Cambiar estado de la habitación
                var habitacion = await _context.Habitaciones.FindAsync(reservacion.HabitacionId);
                if (habitacion != null)
                {
                    habitacion.Estado = "Ocupada";
                }

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    mensaje = "Check-in realizado exitosamente"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        // GET: Modal de Check-Out
        [HttpGet]
        public async Task<IActionResult> ObtenerDetallesCheckOut(int reservacionId)
        {
            var reservacion = await _context.Reservaciones
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                .Include(r => r.CheckInOut)
                .FirstOrDefaultAsync(r => r.Id == reservacionId);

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
                return Json(new
                {
                    success = false,
                    mensaje = "No se encontró registro de check-in"
                });
            }

            var detalles = new
            {
                reservacionId = reservacion.Id,
                huesped = $"{reservacion.Huesped.Nombre} {reservacion.Huesped.Apellido}",
                telefono = reservacion.Huesped.Telefono,
                habitacion = $"Habitación {reservacion.Habitacion.Numero} - {reservacion.Habitacion.Tipo}",
                fechaCheckIn = reservacion.CheckInOut.FechaCheckIn?.ToString("dd/MM/yyyy HH:mm"),
                fechaSalidaProgramada = reservacion.FechaSalida.ToString("dd/MM/yyyy"),
                observacionesCheckIn = reservacion.CheckInOut.Observaciones,
                cantidadPersonas = reservacion.CantidadPersonas,
                diasEstadia = (DateTime.Now.Date - reservacion.CheckInOut.FechaCheckIn.Value.Date).Days + 1
            };

            return Json(new { success = true, datos = detalles });
        }

        // POST: Realizar Check-Out
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RealizarCheckOut([FromBody] CheckOutRequest request)
        {
            try
            {
                var reservacion = await _context.Reservaciones
                    .Include(r => r.CheckInOut)
                    .FirstOrDefaultAsync(r => r.Id == request.ReservacionId);

                if (reservacion == null)
                {
                    return Json(new { success = false, mensaje = "Reservación no encontrada" });
                }

                if (reservacion.Estado != "CheckIn")
                {
                    return Json(new { success = false, mensaje = "Esta reservación no tiene check-in activo" });
                }

                if (reservacion.CheckInOut == null)
                {
                    return Json(new { success = false, mensaje = "No se encontró registro de check-in" });
                }

                // Actualizar CheckInOut
                reservacion.CheckInOut.FechaCheckOut = DateTime.Now;

                // Agregar observaciones del check-out a las existentes
                if (!string.IsNullOrEmpty(request.Observaciones))
                {
                    reservacion.CheckInOut.Observaciones +=
                        string.IsNullOrEmpty(reservacion.CheckInOut.Observaciones)
                        ? $"Check-Out: {request.Observaciones}"
                        : $"\n\nCheck-Out: {request.Observaciones}";
                }

                // Cambiar estado de la reservación
                reservacion.Estado = "Completada";

                // Liberar la habitación
                var habitacion = await _context.Habitaciones.FindAsync(reservacion.HabitacionId);
                if (habitacion != null)
                {
                    habitacion.Estado = "Disponible";
                }

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    mensaje = "Check-out realizado exitosamente. La habitación está disponible nuevamente."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = $"Error: {ex.Message}" });
            }
        }

        // Clases para los requests
        public class CheckInRequest
        {
            public int ReservacionId { get; set; }
            public string? Observaciones { get; set; }
        }

        public class CheckOutRequest
        {
            public int ReservacionId { get; set; }
            public string? Observaciones { get; set; }
        }







        // Método adicional para el controlador CheckInOutController.cs
        // Ver historial de check-ins y check-outs

        // GET: Historial de Check-In/Out
        public async Task<IActionResult> Historial(DateTime? fechaInicio, DateTime? fechaFin)
        {
            // Por defecto, últimos 30 días
            if (!fechaInicio.HasValue)
                fechaInicio = DateTime.Now.AddDays(-30).Date;

            if (!fechaFin.HasValue)
                fechaFin = DateTime.Now.Date;

            var historial = await _context.CheckInOuts
                .Include(c => c.Reservacion)
                    .ThenInclude(r => r.Huesped)
                .Include(c => c.Reservacion)
                    .ThenInclude(r => r.Habitacion)
                .Where(c => c.FechaCheckIn.HasValue &&
                            c.FechaCheckIn.Value.Date >= fechaInicio &&
                            c.FechaCheckIn.Value.Date <= fechaFin)
                .OrderByDescending(c => c.FechaCheckIn)
                .ToListAsync();

            ViewBag.FechaInicio = fechaInicio.Value.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin.Value.ToString("yyyy-MM-dd");

            return View(historial);
        }

        // GET: Estadísticas de Check-In/Out
        //[HttpGet]
        //public async Task<IActionResult> ObtenerEstadisticas(DateTime fechaInicio, DateTime fechaFin)
        //{
        //    var checkIns = await _context.CheckInOuts
        //        .Where(c => c.FechaCheckIn.HasValue &&
        //                    c.FechaCheckIn.Value.Date >= fechaInicio.Date &&
        //                    c.FechaCheckIn.Value.Date <= fechaFin.Date)
        //        .CountAsync();

        //    var checkOuts = await _context.CheckInOuts
        //        .Where(c => c.FechaCheckOut.HasValue &&
        //                    c.FechaCheckOut.Value.Date >= fechaInicio.Date &&
        //                    c.FechaCheckOut.Value.Date <= fechaFin.Date)
        //        .CountAsync();

        //    var activos = await _context.CheckInOuts
        //        .Where(c => c.FechaCheckIn.HasValue && !c.FechaCheckOut.HasValue)
        //        .CountAsync();

        //    var estadiaPromedio = await _context.CheckInOuts
        //        .Where(c => c.FechaCheckIn.HasValue && c.FechaCheckOut.HasValue)
        //        .Select(c => EF.Functions.DateDiffDay(c.FechaCheckIn.Value, c.FechaCheckOut.Value))
        //        .AverageAsync();

        //    return Json(new
        //    {
        //        checkIns,
        //        checkOuts,
        //        activos,
        //        estadiaPromedio = Math.Round(estadiaPromedio ?? 0, 1)
        //    });
        //}
    
    
    
    
    
    }
}