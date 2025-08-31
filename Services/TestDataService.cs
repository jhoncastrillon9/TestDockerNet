using TestDockerNet.DTOs;
using TestDockerNet.Models;
using TestDockerNet.Repositories;

namespace TestDockerNet.Services
{
    /// <summary>
    /// Implementación del servicio para operaciones con datos de prueba
    /// </summary>
    public class TestDataService : ITestDataService
    {
        private readonly ITestDataRepository _repository;

        /// <summary>
        /// Constructor que recibe el repositorio
        /// </summary>
        /// <param name="repository">Repositorio de datos de prueba</param>
        public TestDataService(ITestDataRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Obtiene todos los datos de prueba
        /// </summary>
        /// <returns>Lista de datos de prueba</returns>
        public async Task<IEnumerable<TestDataResponseDto>> GetAllAsync()
        {
            var testData = await _repository.GetAllAsync();
            return testData.Select(MapToResponseDto);
        }

        /// <summary>
        /// Obtiene un dato de prueba por su ID
        /// </summary>
        /// <param name="id">ID del dato de prueba</param>
        /// <returns>Dato de prueba encontrado</returns>
        public async Task<TestDataResponseDto?> GetByIdAsync(int id)
        {
            var testData = await _repository.GetByIdAsync(id);
            return testData != null ? MapToResponseDto(testData) : null;
        }

        /// <summary>
        /// Crea un nuevo dato de prueba
        /// </summary>
        /// <param name="createDto">DTO con los datos a crear</param>
        /// <returns>Dato de prueba creado</returns>
        public async Task<TestDataResponseDto> CreateAsync(CreateTestDataDto createDto)
        {
            var testData = new TestData
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Value = createDto.Value
            };

            var createdData = await _repository.CreateAsync(testData);
            return MapToResponseDto(createdData);
        }

        /// <summary>
        /// Actualiza un dato de prueba existente
        /// </summary>
        /// <param name="id">ID del dato a actualizar</param>
        /// <param name="createDto">DTO con los datos actualizados</param>
        /// <returns>Dato de prueba actualizado</returns>
        public async Task<TestDataResponseDto> UpdateAsync(int id, CreateTestDataDto createDto)
        {
            var existingData = await _repository.GetByIdAsync(id);
            if (existingData == null)
                throw new InvalidOperationException("TestData not found");

            existingData.Name = createDto.Name;
            existingData.Description = createDto.Description;
            existingData.Value = createDto.Value;

            var updatedData = await _repository.UpdateAsync(existingData);
            return MapToResponseDto(updatedData);
        }

        /// <summary>
        /// Elimina un dato de prueba
        /// </summary>
        /// <param name="id">ID del dato a eliminar</param>
        /// <returns>True si se eliminó correctamente</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        /// <summary>
        /// Mapea un modelo TestData a TestDataResponseDto
        /// </summary>
        /// <param name="testData">Modelo de datos</param>
        /// <returns>DTO de respuesta</returns>
        private static TestDataResponseDto MapToResponseDto(TestData testData)
        {
            return new TestDataResponseDto
            {
                Id = testData.Id,
                Name = testData.Name,
                Description = testData.Description,
                Value = testData.Value,
                CreatedAt = testData.CreatedAt,
                IsActive = testData.IsActive
            };
        }
    }
}
