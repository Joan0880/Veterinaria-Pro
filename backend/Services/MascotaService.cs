using backend.Models;
using backend.Repositories;

namespace backend.Services
{
    public class MascotaService
    {
        private readonly MascotaRepository _repo;

        public MascotaService(MascotaRepository repo)
        {
            _repo = repo;
        }

        // 🔥 Obtener todas
        public List<Mascota> ObtenerMascotas()
        {
            return _repo.GetAll();
        }

        // 🔥 Obtener por ID
        public Mascota? ObtenerPorId(int id)
        {
            return _repo.GetById(id);
        }

        // 🔥 Crear
        public Mascota CrearMascota(Mascota m)
        {
            // validación básica
            if (string.IsNullOrWhiteSpace(m.Nombre) || string.IsNullOrWhiteSpace(m.Especie))
                throw new ArgumentException("Nombre y Especie son obligatorios");

            return _repo.Add(m);
        }

        // 🔥 Actualizar
        public Mascota? ActualizarMascota(int id, Mascota m)
        {
            var mascota = _repo.GetById(id);

            if (mascota == null)
                return null;

            // actualizar campos
            mascota.Nombre = m.Nombre;
            mascota.Especie = m.Especie;
            mascota.DuenoId = m.DuenoId;

            return _repo.Update(mascota);
        }

        // 🔥 Eliminar
        public bool EliminarMascota(int id)
        {
            var mascota = _repo.GetById(id);

            if (mascota == null)
                return false;

            return _repo.Delete(id);
        }
    }
}