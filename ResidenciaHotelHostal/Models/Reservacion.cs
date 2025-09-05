namespace ResidenciaHotelHostal.Models
{
    public class Reservacion
    {
        public int Id { get; set; }

        // Llaves foráneas
        public int HuespedId { get; set; }
        public Huesped Huesped { get; set; } = null!;

        public int HabitacionId { get; set; }
        public Habitacion Habitacion { get; set; } = null!;

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        // Datos de la reserva
        public DateTime FechaReserva { get; set; }
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int CantidadPersonas { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime CreadoEn { get; set; }

        // Relación
        public CheckInOut? CheckInOut { get; set; }
    }

}
