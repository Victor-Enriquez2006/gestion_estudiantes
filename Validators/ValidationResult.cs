namespace GestionEstudiantes.Validators
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }

        public List<ValidationError> Errors { get; set; } = new();

        // Método para agregar errores
        public void AddError(string propertyName, string errorMessage)
        {
            Errors.Add(new ValidationError(propertyName, errorMessage));
        }

        // Método que resume todos los errores
        public string GetErrorsSummary()
        {
            return string.Join("; ",
                Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"));
        }
    }

    
}