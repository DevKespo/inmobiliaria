using Microsoft.EntityFrameworkCore;
using InmobiliariaWeb.Models;

namespace InmobiliariaWeb.Data
{
    public class InmobiliariaDbContext : DbContext
    {
        public InmobiliariaDbContext(DbContextOptions<InmobiliariaDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Inmueble> Inmuebles { get; set; } = null!;
        public DbSet<ImagenInmueble> ImagenesInmueble { get; set; } = null!;
        public DbSet<InmuebleCliente> InmuebleClientes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Helper/Explicit config if needed, but conventions cover most cases
            modelBuilder.Entity<Inmueble>()
                .Property(i => i.Precio)
                .HasColumnType("decimal(18, 2)");
        }
    }
}
