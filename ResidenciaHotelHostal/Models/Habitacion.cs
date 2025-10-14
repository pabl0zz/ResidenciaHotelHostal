using System.ComponentModel.DataAnnotations;

namespace ResidenciaHotelHostal.Models
{
    public class Habitacion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de habitación es obligatorio")]
        [StringLength(10, ErrorMessage = "El número no puede tener más de 10 caracteres")]
        public string Numero { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo de habitación es obligatorio")]
        [StringLength(50, ErrorMessage = "El tipo no puede tener más de 50 caracteres")]
        public string Tipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 999999.99, ErrorMessage = "El precio debe estar entre 0.01 y 999,999.99")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La capacidad es obligatoria")]
        [Range(1, 50, ErrorMessage = "La capacidad debe estar entre 1 y 50 personas")]
        public int Capacidad { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public string Estado { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        public string? Descripcion { get; set; }

        // Relaciones
        public ICollection<Reservacion>? Reservaciones { get; set; }
        public ICollection<HabitacionInventario>? HabitacionInventarios { get; set; }
    }

}
