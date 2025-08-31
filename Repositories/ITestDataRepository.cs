using TestDockerNet.Models;

namespace TestDockerNet.Repositories
{
    /// <summary>
    /// Interfaz del repositorio para operaciones con datos de prueba
    /// </summary>
    public interface ITestDataRepository
    {
        /// <summary>
        /// Obtiene todos los datos de prueba activos
        /// </summary>
        /// <returns>Lista de datos de prueba</returns>
        Task<IEnumerable<TestData>> GetAllAsync();

        /// <summary>
        /// Obtiene un dato de prueba por su ID
        /// </summary>
        /// <param name="id">ID del dato de prueba</param>
        /// <returns>Dato de prueba encontrado o null</returns>
        Task<TestData?> GetByIdAsync(int id);

        /// <summary>
        /// Crea un nuevo dato de prueba
        /// </summary>
        /// <param name="testData">Dato de prueba a crear</param>
        /// <returns>Dato de prueba creado</returns>
        Task<TestData> CreateAsync(TestData testData);

        /// <summary>
        /// Actualiza un dato de prueba existente
        /// </summary>
        /// <param name="testData">Dato de prueba a actualizar</param>
        /// <returns>Dato de prueba actualizado</returns>
        Task<TestData> UpdateAsync(TestData testData);

        /// <summary>
        /// Elimina un dato de prueba por su ID
        /// </summary>
        /// <param name="id">ID del dato de prueba a eliminar</param>
        /// <returns>True si se eliminó correctamente</returns>
        Task<bool> DeleteAsync(int id);
    }
}
