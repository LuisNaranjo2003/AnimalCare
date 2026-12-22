
using AnimalCare.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCare.API.Data
{
    public class AnimalCareContext : DbContext
    {
        public AnimalCareContext(DbContextOptions<AnimalCareContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Veterinario> Veterinarios { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Nombres de las tablas
            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<Mascota>().ToTable("Mascota");
            modelBuilder.Entity<Veterinario>().ToTable("Veterinario");
            modelBuilder.Entity<Cita>().ToTable("Cita");
            modelBuilder.Entity<Usuario>().ToTable("Usuario");

            // Relación: Cliente - Mascota
            modelBuilder.Entity<Mascota>()
                .HasOne(m => m.Cliente)
                .WithMany(c => c.Mascotas)
                .HasForeignKey(m => m.ClienteID)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación: Mascota - Cita
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Mascota)
                .WithMany(m => m.Citas)
                .HasForeignKey(c => c.MascotaID)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación: Veterinario - Cita
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Veterinario)
                .WithMany(v => v.Citas)
                .HasForeignKey(c => c.VeterinarioID)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice único para la cédula del cliente
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Cedula)
                .IsUnique();

            // Índice único para la cédula del veterinario
            modelBuilder.Entity<Veterinario>()
                .HasIndex(v => v.Cedula)
                .IsUnique();

            // Índice único para el nombre de usuario
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario)
                .IsUnique();

            // Índice único para el correo electrónico
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();
        }
    }
}
