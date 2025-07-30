using Examen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Examen.Persistence.Context
{
    public class ExamenContext: DbContext
    {
        public ExamenContext(DbContextOptions<ExamenContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }

        public DbSet<Factura> Factura { get; set; } 

        public DbSet<Cliente> Cliente { get; set; }

        public DbSet<DetalleFactura> DetalleFactura { get; set; }
        }
}
