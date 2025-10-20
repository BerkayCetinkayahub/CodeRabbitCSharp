using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyCSharpProject.Models;

namespace MyCSharpProject.Services
{
    /// <summary>
    /// Service class for handling example data operations
    /// </summary>
    public class ExampleService
    {
        private readonly List<ExampleModel> _examples;
        
        /// <summary>
        /// Initializes a new instance of the ExampleService class
        /// </summary>
        public ExampleService()
        {
            _examples = new List<ExampleModel>
            {
                new ExampleModel { Id = 1, Name = "Example 1", Description = "First example", CreatedAt = DateTime.Now.AddDays(-10) },
                new ExampleModel { Id = 2, Name = "Example 2", Description = "Second example", CreatedAt = DateTime.Now.AddDays(-5) },
                new ExampleModel { Id = 3, Name = "Example 3", Description = "Third example", CreatedAt = DateTime.Now.AddDays(-1) }
            };
        }
        
        /// <summary>
        /// Gets all example data
        /// </summary>
        /// <returns>List of example strings</returns>
        public List<string> GetExampleData()
        {
            return _examples.Select(e => e.Name).ToList();
        }
        
        /// <summary>
        /// Gets all example models
        /// </summary>
        /// <returns>List of example models</returns>
        public async Task<List<ExampleModel>> GetAllExamplesAsync()
        {
            // Simulate async operation
            await Task.Delay(100);
            return _examples.Where(e => e.IsActive).ToList();
        }
        
        /// <summary>
        /// Gets an example by ID
        /// </summary>
        /// <param name="id">The ID to search for</param>
        /// <returns>The example model or null if not found</returns>
        public async Task<ExampleModel?> GetExampleByIdAsync(int id)
        {
            await Task.Delay(50);
            return _examples.FirstOrDefault(e => e.Id == id && e.IsActive);
        }
        
        /// <summary>
        /// Creates a new example
        /// </summary>
        /// <param name="example">The example to create</param>
        /// <returns>The created example or null if validation fails</returns>
        public async Task<ExampleModel?> CreateExampleAsync(ExampleModel example)
        {
            if (example == null || !example.IsValid())
            {
                return null;
            }
            
            await Task.Delay(100);
            
            // Check if ID already exists
            if (_examples.Any(e => e.Id == example.Id))
            {
                return null;
            }
            
            example.CreatedAt = DateTime.Now;
            _examples.Add(example);
            return example;
        }
        
        /// <summary>
        /// Updates an existing example
        /// </summary>
        /// <param name="id">The ID of the example to update</param>
        /// <param name="updatedExample">The updated example data</param>
        /// <returns>True if successful, false otherwise</returns>
        public async Task<bool> UpdateExampleAsync(int id, ExampleModel updatedExample)
        {
            if (updatedExample == null || !updatedExample.IsValid())
            {
                return false;
            }
            
            await Task.Delay(100);
            
            var existingExample = _examples.FirstOrDefault(e => e.Id == id);
            if (existingExample == null)
            {
                return false;
            }
            
            existingExample.Name = updatedExample.Name;
            existingExample.Description = updatedExample.Description;
            existingExample.IsActive = updatedExample.IsActive;
            
            return true;
        }
        
        /// <summary>
        /// Deletes an example by ID
        /// </summary>
        /// <param name="id">The ID of the example to delete</param>
        /// <returns>True if successful, false otherwise</returns>
        public async Task<bool> DeleteExampleAsync(int id)
        {
            await Task.Delay(50);
            
            var example = _examples.FirstOrDefault(e => e.Id == id);
            if (example == null)
            {
                return false;
            }
            
            _examples.Remove(example);
            return true;
        }
        
        /// <summary>
        /// Searches examples by name
        /// </summary>
        /// <param name="searchTerm">The search term</param>
        /// <returns>List of matching examples</returns>
        public async Task<List<ExampleModel>> SearchExamplesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return new List<ExampleModel>();
            }
            
            await Task.Delay(100);
            
            return _examples.Where(e => 
                e.IsActive && 
                (e.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                 e.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }
    }
}