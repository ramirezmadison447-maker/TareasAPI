namespace TareasAPI.Models
{
    public class Tarea
    {
        public int Id { get; set;}
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public Prioridad Prioridad { get; set; }
        public DateOnly FechaLimite { get; set; }


    }
}
