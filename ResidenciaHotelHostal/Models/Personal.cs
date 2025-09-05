namespace ResidenciaHotelHostal.Models
{
    public class Personal
    {
        public int Id { get; set; }

        // Relación con Usuario
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public string Puesto { get; set; } = string.Empty;
        public string Turno { get; set; } = string.Empty;
        public DateTime CreadoEn { get; set; }
    }

}
