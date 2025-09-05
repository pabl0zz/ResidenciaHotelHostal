namespace ResidenciaHotelHostal.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public DateTime CreadoEn { get; set; }

        // Relaciones
        public ICollection<Reservacion>? Reservaciones { get; set; }
        public Personal? Personal { get; set; }
    }



}
