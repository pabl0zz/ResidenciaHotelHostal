using ResidenciaHotelHostal.Models;
using Microsoft.EntityFrameworkCore;

namespace ResidenciaHotelHostal.Services
{
    public class ReservacionService
    {
        private readonly HotelDbContext _context;

        public ReservacionService(HotelDbContext context)
        {
            _context = context;
        }

        // Verificar si una habitación está disponible
        public async Task<bool> VerificarDisponibilidad(
            int habitacionId,
            DateTime fechaEntrada,
            DateTime fechaSalida,
            int? reservacionIdExcluir = null)
        {
            var conflictos = await _context.Reservaciones
                .Where(r => r.HabitacionId == habitacionId)
                .Where(r => r.Estado == "Confirmada" ||
                           r.Estado == "Pendiente" ||
                           r.Estado == "CheckIn")
                .Where(r => r.FechaEntrada < fechaSalida &&
                           r.FechaSalida > fechaEntrada)
                .Where(r => reservacionIdExcluir == null || r.Id != reservacionIdExcluir)
                .AnyAsync();

            return !conflictos; // true = disponible
        }

        // Obtener habitaciones disponibles en un rango de fechas
        public async Task<List<Habitacion>> ObtenerHabitacionesDisponibles(
            DateTime fechaEntrada,
            DateTime fechaSalida,
            string? tipo = null,
            int? capacidadMinima = null)
        {
            // Todas las habitaciones activas
            var habitacionesQuery = _context.Habitaciones
                .Where(h => h.Estado != "Mantenimiento");

            // Filtros opcionales
            if (!string.IsNullOrEmpty(tipo))
                habitacionesQuery = habitacionesQuery.Where(h => h.Tipo == tipo);

            if (capacidadMinima.HasValue)
                habitacionesQuery = habitacionesQuery.Where(h => h.Capacidad >= capacidadMinima.Value);

            var todasHabitaciones = await habitacionesQuery.ToListAsync();

            // Habitaciones con conflictos
            var habitacionesOcupadas = await _context.Reservaciones
                .Where(r => r.Estado == "Confirmada" ||
                           r.Estado == "Pendiente" ||
                           r.Estado == "CheckIn")
                .Where(r => r.FechaEntrada < fechaSalida &&
                           r.FechaSalida > fechaEntrada)
                .Select(r => r.HabitacionId)
                .Distinct()
                .ToListAsync();

            // Resta: Todas - Ocupadas = Disponibles
            return todasHabitaciones
                .Where(h => !habitacionesOcupadas.Contains(h.Id))
                .ToList();
        }

        // Obtener color según estado
        public string ObtenerColorPorEstado(string estado)
        {
            return estado switch
            {
                "Pendiente" => "#ffc107",    // Amarillo
                "Confirmada" => "#28a745",   // Verde
                "CheckIn" => "#007bff",      // Azul
                "Completada" => "#6c757d",   // Gris
                "Cancelada" => "#dc3545",    // Rojo
                _ => "#6c757d"               // Gris por defecto
            };
        }
    }
}