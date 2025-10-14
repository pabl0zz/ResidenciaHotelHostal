using System.ComponentModel.DataAnnotations;

namespace ResidenciaHotelHostal.Models
{
    public class Huesped
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede tener más de 100 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        [StringLength(150, ErrorMessage = "El correo no puede tener más de 150 caracteres")]
        public string? Correo { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(20, ErrorMessage = "El teléfono no puede tener más de 20 caracteres")]
        [RegularExpression(@"^\+\d{1,3}\s\d{10}$", ErrorMessage = "El teléfono debe tener el formato: +52 1234567890")]
        public string Telefono { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La dirección no puede tener más de 500 caracteres")]
        public string? Direccion { get; set; }

        public DateTime CreadoEn { get; set; } = DateTime.Now;

        // Relaciones
        public ICollection<Reservacion>? Reservaciones { get; set; }
    }

}
