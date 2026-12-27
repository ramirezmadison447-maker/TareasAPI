using System.ComponentModel.DataAnnotations;
using TareasAPI.Models;
using TareasAPI.Validation;

namespace TareasAPI.Dtos
{
    public class ActualizarTareaDto
    {
        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        public Prioridad Prioridad { get; set; }

        [Required]
        [FechaNoPasada(ErrorMessage = "La fecha límite no puede ser pasada.")]
        public DateOnly? FechaLimite { get; set; }

        
    }
}
