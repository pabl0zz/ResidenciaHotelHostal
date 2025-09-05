namespace ResidenciaHotelHostal.Models
{
    public class HabitacionInventario
    {
        public int HabitacionId { get; set; }
        public Habitacion Habitacion { get; set; } = null!;

        public int InventarioId { get; set; }
        public Inventario Inventario { get; set; } = null!;

        public int Cantidad { get; set; }
    }

}
