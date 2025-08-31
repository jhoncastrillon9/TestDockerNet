using Microsoft.AspNetCore.Mvc;
using TestDockerNet.DTOs;
using TestDockerNet.Services;

namespace TestDockerNet.Controllers
{
    /// <summary>
    /// Controlador para operaciones con datos de prueba
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TestDataController : ControllerBase
    {
        private readonly ITestDataService _service;
        private readonly ILogger<TestDataController> _logger;

        /// <summary>
        /// Constructor que recibe el servicio y logger
        /// </summary>
        /// <param name="service">Servicio de datos de prueba</param>
        /// <param name="logger">Logger de la aplicación</param>
        public TestDataController(ITestDataService service, ILogger<TestDataController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los datos de prueba
        /// </summary>
        /// <returns>Lista de datos de prueba</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TestDataResponseDto>>> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all test data");
                return StatusCode(500, "An error occurred while retrieving the data");
            }
        }

        /// <summary>
        /// Obtiene un dato de prueba por su ID
        /// </summary>
        /// <param name="id">ID del dato de prueba</param>
        /// <returns>Dato de prueba encontrado</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<TestDataResponseDto>> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                    return NotFound($"TestData with ID {id} not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting test data with ID {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the data");
            }
        }

        /// <summary>
        /// Crea un nuevo dato de prueba
        /// </summary>
        /// <param name="createDto">DTO con los datos a crear</param>
        /// <returns>Dato de prueba creado</returns>
        [HttpPost]
        public async Task<ActionResult<TestDataResponseDto>> Create([FromBody] CreateTestDataDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _service.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating test data");
                return StatusCode(500, "An error occurred while creating the data");
            }
        }

        /// <summary>
        /// Actualiza un dato de prueba existente
        /// </summary>
        /// <param name="id">ID del dato a actualizar</param>
        /// <param name="updateDto">DTO con los datos actualizados</param>
        /// <returns>Dato de prueba actualizado</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<TestDataResponseDto>> Update(int id, [FromBody] CreateTestDataDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _service.UpdateAsync(id, updateDto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "TestData with ID {Id} not found for update", id);
                return NotFound($"TestData with ID {id} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating test data with ID {Id}", id);
                return StatusCode(500, "An error occurred while updating the data");
            }
        }

        /// <summary>
        /// Elimina un dato de prueba
        /// </summary>
        /// <param name="id">ID del dato a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);
                if (!result)
                    return NotFound($"TestData with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting test data with ID {Id}", id);
                return StatusCode(500, "An error occurred while deleting the data");
            }
        }
    }
}
