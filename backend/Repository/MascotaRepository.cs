using backend.Data;
using backend.Models;

namespace backend.Repositories
{
    public class MascotaRepository
    {
        private readonly VeterinariaContext _context;

        public MascotaRepository(VeterinariaContext context)
        {
            _context = context;
        }

        public Mascota Add(Mascota m)
        {
            _context.Mascotas.Add(m);
            _context.SaveChanges(); // 🔥 Obligatorio para persistencia en SQL Server
            return m;
        }

        public List<Mascota> GetAll()
        {
            return _context.Mascotas.ToList();
        }
    }
}