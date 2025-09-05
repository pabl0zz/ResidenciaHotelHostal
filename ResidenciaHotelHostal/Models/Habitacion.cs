namespace ResidenciaHotelHostal.Models
{
    public class Habitacion
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Capacidad { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        // Relaciones
        public ICollection<Reservacion>? Reservaciones { get; set; }
        public ICollection<HabitacionInventario>? HabitacionInventarios { get; set; }
    }

}
