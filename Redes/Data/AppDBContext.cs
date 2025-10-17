using Microsoft.EntityFrameworkCore;
using Redes.Models;

namespace Redes.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }

        public DbSet<Empleado> empleados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Empleado>(tb =>
            {
                tb.HasKey(col => col.IdEmpleado);

                tb.Property(col => col.IdEmpleado)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd();

                tb.Property(col => col.NombreEmpleado).HasMaxLength(80);
                tb.Property(col => col.Correo).HasMaxLength(50);

            });

            modelBuilder.Entity<Empleado>().ToTable("Empleado");

        }
    }
}
