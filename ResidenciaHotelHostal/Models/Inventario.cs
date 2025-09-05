namespace ResidenciaHotelHostal.Models
{
    public class Inventario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public int Cantidad { get; set; }
        public string Tipo { get; set; } = string.Empty;

        // Relaciones
        public ICollection<HabitacionInventario>? HabitacionInventarios { get; set; }
    }

}
