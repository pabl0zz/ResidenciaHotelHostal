using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ResidenciaHotelHostal.Models
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options) { }

        // Tablas (DbSet)
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Huesped> Huespedes { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Reservacion> Reservaciones { get; set; }
        public DbSet<CheckInOut> CheckInOuts { get; set; }
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<HabitacionInventario> HabitacionInventarios { get; set; }
        public DbSet<Personal> Personal { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Llave compuesta para tabla intermedia
            modelBuilder.Entity<HabitacionInventario>()
                .HasKey(hi => new { hi.HabitacionId, hi.InventarioId });

            // Usuario - Personal (1:1)
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Personal)
                .WithOne(p => p.Usuario)
                .HasForeignKey<Personal>(p => p.UsuarioId);

            // Usuario - Reservaciones (1:N)
            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Reservaciones)
                .WithOne(r => r.Usuario)
                .HasForeignKey(r => r.UsuarioId);

            // Huesped - Reservaciones (1:N)
            modelBuilder.Entity<Huesped>()
                .HasMany(h => h.Reservaciones)
                .WithOne(r => r.Huesped)
                .HasForeignKey(r => r.HuespedId);

            // Habitacion - Reservaciones (1:N)
            modelBuilder.Entity<Habitacion>()
                .HasMany(h => h.Reservaciones)
                .WithOne(r => r.Habitacion)
                .HasForeignKey(r => r.HabitacionId);

            // Reservacion - CheckInOut (1:1)
            modelBuilder.Entity<Reservacion>()
                .HasOne(r => r.CheckInOut)
                .WithOne(c => c.Reservacion)
                .HasForeignKey<CheckInOut>(c => c.ReservacionId);

            // Habitacion - HabitacionInventario (N:M)
            modelBuilder.Entity<HabitacionInventario>()
                .HasOne(hi => hi.Habitacion)
                .WithMany(h => h.HabitacionInventarios)
                .HasForeignKey(hi => hi.HabitacionId);

            modelBuilder.Entity<HabitacionInventario>()
                .HasOne(hi => hi.Inventario)
                .WithMany(i => i.HabitacionInventarios)
                .HasForeignKey(hi => hi.InventarioId);
        }
    }
}
