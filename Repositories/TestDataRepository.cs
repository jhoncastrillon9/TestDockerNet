using Microsoft.EntityFrameworkCore;
using TestDockerNet.Data;
using TestDockerNet.Models;

namespace TestDockerNet.Repositories
{
    /// <summary>
    /// Implementación del repositorio para operaciones con datos de prueba
    /// </summary>
    public class TestDataRepository : ITestDataRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Constructor que recibe el contexto de la base de datos
        /// </summary>
        /// <param name="context">Contexto de Entity Framework</param>
        public TestDataRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los datos de prueba activos
        /// </summary>
        /// <returns>Lista de datos de prueba</returns>
        public async Task<IEnumerable<TestData>> GetAllAsync()
        {
            return await _context.TestData
                .Where(t => t.IsActive)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un dato de prueba por su ID
        /// </summary>
        /// <param name="id">ID del dato de prueba</param>
        /// <returns>Dato de prueba encontrado o null</returns>
        public async Task<TestData?> GetByIdAsync(int id)
        {
            return await _context.TestData
                .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);
        }

        /// <summary>
        /// Crea un nuevo dato de prueba
        /// </summary>
        /// <param name="testData">Dato de prueba a crear</param>
        /// <returns>Dato de prueba creado</returns>
        public async Task<TestData> CreateAsync(TestData testData)
        {
            testData.CreatedAt = DateTime.UtcNow;
            testData.IsActive = true;
            
            _context.TestData.Add(testData);
            await _context.SaveChangesAsync();
            
            return testData;
        }

        /// <summary>
        /// Actualiza un dato de prueba existente
        /// </summary>
        /// <param name="testData">Dato de prueba a actualizar</param>
        /// <returns>Dato de prueba actualizado</returns>
        public async Task<TestData> UpdateAsync(TestData testData)
        {
            var existingData = await _context.TestData.FindAsync(testData.Id);
            if (existingData == null)
                throw new InvalidOperationException("TestData not found");

            existingData.Name = testData.Name;
            existingData.Description = testData.Description;
            existingData.Value = testData.Value;
            existingData.IsActive = testData.IsActive;

            await _context.SaveChangesAsync();
            return existingData;
        }

        /// <summary>
        /// Elimina un dato de prueba por su ID (soft delete)
        /// </summary>
        /// <param name="id">ID del dato de prueba a eliminar</param>
        /// <returns>True si se eliminó correctamente</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var testData = await _context.TestData.FindAsync(id);
            if (testData == null)
                return false;

            testData.IsActive = false;
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}
