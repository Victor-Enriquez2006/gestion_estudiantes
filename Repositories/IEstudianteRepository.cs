using GestionEstudiantes.Models;

namespace GestionEstudiantes.Repositories
{
    public interface IEstudianteRepository
    {
        // Obtener todos los estudiantes
        Task<List<Estudiante>> GetAllAsync();

        // Obtener estudiante por ID
        Task<Estudiante?> GetByIdAsync(int id);

        // Agregar estudiante
        Task AddAsync(Estudiante estudiante);

        // Actualizar estudiante
        Task UpdateAsync(Estudiante estudiante);

        // Eliminar estudiante por ID
        Task DeleteAsync(int id);

        // Verificar existencia
        Task<bool> ExistsAsync(int id);

        // Contar estudiantes
        Task<int> CountAsync();
    }
}