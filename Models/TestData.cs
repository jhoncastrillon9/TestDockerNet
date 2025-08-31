using System.ComponentModel.DataAnnotations;

namespace TestDockerNet.Models
{
    /// <summary>
    /// Modelo que representa los datos de prueba para almacenar en la base de datos
    /// </summary>
    public class TestData
    {
        /// <summary>
        /// Identificador único del registro
        /// </summary>
        public int Id { get; set; }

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
        public decimal Value { get; set; }

        /// <summary>
        /// Fecha de creación del registro
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
