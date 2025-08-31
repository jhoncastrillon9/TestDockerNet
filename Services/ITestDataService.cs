using TestDockerNet.DTOs;

namespace TestDockerNet.Services
{
    /// <summary>
    /// Interfaz del servicio para operaciones con datos de prueba
    /// </summary>
    public interface ITestDataService
    {
        /// <summary>
        /// Obtiene todos los datos de prueba
        /// </summary>
        /// <returns>Lista de datos de prueba</returns>
        Task<IEnumerable<TestDataResponseDto>> GetAllAsync();

        /// <summary>
        /// Obtiene un dato de prueba por su ID
        /// </summary>
        /// <param name="id">ID del dato de prueba</param>
        /// <returns>Dato de prueba encontrado</returns>
        Task<TestDataResponseDto?> GetByIdAsync(int id);

        /// <summary>
        /// Crea un nuevo dato de prueba
        /// </summary>
        /// <param name="createDto">DTO con los datos a crear</param>
        /// <returns>Dato de prueba creado</returns>
        Task<TestDataResponseDto> CreateAsync(CreateTestDataDto createDto);

        /// <summary>
        /// Actualiza un dato de prueba existente
        /// </summary>
        /// <param name="id">ID del dato a actualizar</param>
        /// <param name="createDto">DTO con los datos actualizados</param>
        /// <returns>Dato de prueba actualizado</returns>
        Task<TestDataResponseDto> UpdateAsync(int id, CreateTestDataDto createDto);

        /// <summary>
        /// Elimina un dato de prueba
        /// </summary>
        /// <param name="id">ID del dato a eliminar</param>
        /// <returns>True si se eliminó correctamente</returns>
        Task<bool> DeleteAsync(int id);
    }
}
