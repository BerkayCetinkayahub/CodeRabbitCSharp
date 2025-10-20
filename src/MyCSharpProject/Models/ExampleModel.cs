using System;
using System.ComponentModel.DataAnnotations;

namespace MyCSharpProject.Models
{
    /// <summary>
    /// Represents an example model with basic properties and validation
    /// </summary>
    public class ExampleModel
    {
        /// <summary>
        /// Gets or sets the unique identifier
        /// </summary>
        [Required]
        public int Id { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the example
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the description
        /// </summary>
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the creation date
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        /// <summary>
        /// Gets or sets whether the example is active
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// Validates the model and returns validation errors
        /// </summary>
        /// <returns>True if valid, false otherwise</returns>
        public bool IsValid()
        {
            return Id > 0 && !string.IsNullOrWhiteSpace(Name) && Name.Length >= 2;
        }
        
        /// <summary>
        /// Returns a string representation of the model
        /// </summary>
        /// <returns>String representation</returns>
        public override string ToString()
        {
            return $"ExampleModel: Id={Id}, Name={Name}, Active={IsActive}";
        }
    }
}