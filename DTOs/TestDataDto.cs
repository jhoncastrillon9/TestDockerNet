using System.ComponentModel.DataAnnotations;

namespace TestDockerNet.DTOs
{
    /// <summary>
    /// DTO para crear nuevos datos de prueba
    /// </summary>
    public class CreateTestDataDto
    {
        /// <summary>
        /// Nombre o título del dato de prueba
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descripción del dato de prueba
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Valor numérico del dato de prueba
        /// </summary>
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Value { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta de datos de prueba
    /// </summary>
    public class TestDataResponseDto
    {
        /// <summary>
        /// Identificador único del registro
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre o título del dato de prueba
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descripción del dato de prueba
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Valor numérico del dato de prueba
        /// </summary>
        public decimal Value { get; set; }

        /// <summary>
        /// Fecha de creación del registro
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; }
    }
}
