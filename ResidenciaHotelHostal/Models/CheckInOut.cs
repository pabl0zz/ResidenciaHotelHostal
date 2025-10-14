namespace ResidenciaHotelHostal.Models
{
    public class CheckInOut
    {
        public int Id { get; set; }

        // Relación 1:1 con Reservación
        public int ReservacionId { get; set; }
        public Reservacion Reservacion { get; set; } = null!;

        public DateTime? FechaCheckIn { get; set; }
        public DateTime? FechaCheckOut { get; set; }
        public string? Observaciones { get; set; }
    }

    public class CheckOutRequest
    {
        public int ReservacionId { get; set; }
        public string? Observaciones { get; set; }
    }

}
