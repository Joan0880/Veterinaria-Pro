using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data
{
    public class VeterinariaContext : DbContext
    {
        public VeterinariaContext(DbContextOptions<VeterinariaContext> options)
            : base(options) { }

        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Dueno> Duenos { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Consulta> Consultas { get; set; }
    }
}