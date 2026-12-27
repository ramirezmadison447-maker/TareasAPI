using System.ComponentModel.DataAnnotations;

namespace TareasAPI.Validation
{
    public class FechaNoPasadaAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not DateOnly date) return true;
            return date >= DateOnly.FromDateTime(DateTime.Today);
        }
    }
}
