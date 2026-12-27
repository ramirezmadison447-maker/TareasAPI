using Microsoft.AspNetCore.Mvc;
using TareasAPI.Models;
using TareasAPI.Services;
using TareasAPI.Dtos;

namespace TareasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        private readonly TareaService _service;

        public TareasController(TareaService service)
        {
            _service = service;
        }

        [HttpPost]
        public ActionResult<Tarea> Crear(CrearTareaDto dto)
        {
            var tarea = _service.Crear(dto);
            return Created($"/api/tareas/{tarea.Id}", tarea);

        }

        [HttpGet]

        public ActionResult<IReadOnlyList<Tarea>> ObtenerTareas()
        {
            return Ok(_service.ObtenerTodas());
        }

        [HttpGet("{id}")]
        public ActionResult<Tarea> ObtenerTareaPorId(int id)
        {
            var tarea = _service.ObtenerPorId(id);
            if (tarea == null)
            {
                return NotFound();
            }
            return Ok(tarea);
        }

        [HttpDelete("{id}")]
        public ActionResult EliminarTarea(int id)
        {
            var eliminada = _service.Eliminar(id);
            if (!eliminada)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPut("{id}")]
        public ActionResult ActualizarTarea(int id, ActualizarTareaDto dto)
        {
            var actualizada = _service.Actualizar(id, dto);
            if (!actualizada)
            {
                return NotFound();
            }
            return NoContent();
        }
    }

    
}
