using System.ComponentModel.DataAnnotations;

namespace ResidenciaHotelHostal.Models
{
public class Reservacion
{
    public int Id { get; set; }
    
    // Llaves foráneas con validación
    [Required(ErrorMessage = "Debe seleccionar un huésped")]
    public int HuespedId { get; set; }
    
    [Required(ErrorMessage = "Debe seleccionar una habitación")]
    public int HabitacionId { get; set; }
    
    [Required(ErrorMessage = "Debe seleccionar un usuario")]
    public int UsuarioId { get; set; }
    
    // Propiedades de navegación sin validación
    public Huesped? Huesped { get; set; }
    public Habitacion? Habitacion { get; set; }
    public Usuario? Usuario { get; set; }
    
    // Datos de la reserva
    [Required(ErrorMessage = "La fecha de reserva es obligatoria")]
    public DateTime FechaReserva { get; set; }
    
    [Required(ErrorMessage = "La fecha de entrada es obligatoria")]
    public DateTime FechaEntrada { get; set; }
    
    [Required(ErrorMessage = "La fecha de salida es obligatoria")]
    public DateTime FechaSalida { get; set; }

        // CantidadPersonas ahora es OPCIONAL
        [Range(1, 50, ErrorMessage = "La cantidad debe ser entre 1 y 20 personas")]
        [Required(ErrorMessage = "Ingrese el numero de personas")]
        public int CantidadPersonas { get; set; }  // Ahora es nullable

        [Required(ErrorMessage = "El estado es obligatorio")]
    [StringLength(50)]
    public string Estado { get; set; } = string.Empty;
    
    public DateTime CreadoEn { get; set; }
    
    // Relación
    public CheckInOut? CheckInOut { get; set; }
}

}
