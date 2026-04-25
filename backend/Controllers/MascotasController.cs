using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/mascotas")]
    public class MascotasController : ControllerBase
    {
        private readonly MascotaService _service;

        public MascotasController(MascotaService service)
        {
            _service = service;
        }

        // 🔥 Obtener todas
        [HttpGet]
        public IActionResult Get()
        {
            var lista = _service.ObtenerMascotas();
            return Ok(lista);
        }

        // 🔥 Obtener por ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var mascota = _service.ObtenerPorId(id);

            if (mascota == null)
                return NotFound("No encontrada");

            return Ok(mascota);
        }

        // 🔥 Crear
        [HttpPost]
        public IActionResult Post([FromBody] Mascota m)
        {
            if (m == null)
                return BadRequest("Datos inválidos");

            var creada = _service.CrearMascota(m);
            return Ok(creada);
        }

        // 🔥 Actualizar
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Mascota m)
        {
            if (m == null)
                return BadRequest("Datos inválidos");

            var actualizada = _service.ActualizarMascota(id, m);

            if (actualizada == null)
                return NotFound("No encontrada");

            return Ok(actualizada);
        }

        // 🔥 Eliminar
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var eliminado = _service.EliminarMascota(id);

            if (!eliminado)
                return NotFound("No encontrada");

            return Ok(new { mensaje = "Eliminado correctamente" });
        }

        // 🔥 Test
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("FUNCIONANDO");
        }
    }
}