
using Microsoft.AspNetCore.Http.HttpResults;
using TareasAPI.Dtos;
using TareasAPI.Models;

namespace TareasAPI.Services
{
    public class TareaService
    {
        private readonly List<Tarea> _tareas = new();
        private int _nextId = 1;

        public Tarea Crear(CrearTareaDto dto)
        {
            
            var tarea = new Tarea
            {
                Id = _nextId++,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion ?? string.Empty,
                Prioridad = dto.Prioridad,
                FechaLimite = dto.FechaLimite!.Value

            };
            _tareas.Add(tarea);
            return tarea;
        }

        public IReadOnlyList<Tarea> ObtenerTodas()
        {
            return _tareas.AsReadOnly();
        }

        public Tarea? ObtenerPorId(int id)
        {
            return _tareas.FirstOrDefault(t => t.Id == id);

            
        }

        public bool Eliminar(int id)
        {
            var tarea = ObtenerPorId(id);
            if (tarea == null)
            {
                return false;
            }
            _tareas.Remove(tarea);
            return true;
        }

        public bool Actualizar(int id, ActualizarTareaDto dto)
        {
            var tarea = ObtenerPorId(id);
            if (tarea == null)
            {
                return false;
            }
            tarea.Titulo = dto.Titulo;
            tarea.Descripcion = dto.Descripcion ?? string.Empty;
            tarea.Prioridad = dto.Prioridad;
            tarea.FechaLimite = dto.FechaLimite!.Value;
            return true;
        }
    }
}
