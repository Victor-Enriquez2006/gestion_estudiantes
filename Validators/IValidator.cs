namespace GestionEstudiantes.Validators
{
    public interface IValidator<T>
    {
        // Método que valida una entidad
        ValidationResult Validate(T entity);
        // Método que verifica si es válida
        bool IsValid(T entity);
    }
}