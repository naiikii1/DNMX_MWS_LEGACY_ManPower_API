using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Models
{
    public class ManpowerContext : DbContext
    {
        public ManpowerContext(DbContextOptions<ManpowerContext> options)
            : base(options)
        {
        }

        public DbSet<PlantaModel> Plantas => Set<PlantaModel>();
        public DbSet<DepartamentoModel> Departamentos => Set<DepartamentoModel>();
        public DbSet<AreaModel> Areas => Set<AreaModel>();
        public DbSet<LineaModel> Lineas => Set<LineaModel>();
        public DbSet<ProcesoModel> Procesos => Set<ProcesoModel>();
        public DbSet<TurnoModel> Turnos => Set<TurnoModel>();
        public DbSet<EmpleadoModel> Empleados => Set<EmpleadoModel>();
        public DbSet<RegistroModel> Registros => Set<RegistroModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PlantaModel>()
                .ToTable("planta", "dbo", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<DepartamentoModel>()
                .ToTable("departamento", "dbo", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<AreaModel>()
                .ToTable("area", "dbo", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<LineaModel>()
                .ToTable("linea", "dbo", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<ProcesoModel>()
                .ToTable("proceso", "dbo", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<TurnoModel>()
                .ToTable("turno", "dbo", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<EmpleadoModel>()
                .ToTable("empleado", "dbo", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<RegistroModel>()
                .ToTable("registro", "dbo", t => t.ExcludeFromMigrations());
        }
    }
}