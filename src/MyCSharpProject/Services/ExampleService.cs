using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyCSharpProject.Models;
using MyCSharpProject.Utilities;

namespace MyCSharpProject.Services
{
    /// <summary>
    /// Service class for handling example data operations
    /// </summary>
    public class ExampleService
    {
        private readonly List<ExampleModel> _examples;
        private readonly CacheService<List<ExampleModel>> _cache;
        private readonly Logger _logger;
        private readonly object _lockObject = new object();
        
        /// <summary>
        /// Initializes a new instance of the ExampleService class
        /// </summary>
        /// <param name="cacheService">Optional cache service for performance optimization</param>
        /// <param name="logger">Optional logger for logging operations</param>
        public ExampleService(CacheService<List<ExampleModel>>? cacheService = null, Logger? logger = null)
        {
            _examples = new List<ExampleModel>
            {
                new ExampleModel { Id = 1, Name = "Example 1", Description = "First example", CreatedAt = DateTime.Now.AddDays(-10) },
                new ExampleModel { Id = 2, Name = "Example 2", Description = "Second example", CreatedAt = DateTime.Now.AddDays(-5) },
                new ExampleModel { Id = 3, Name = "Example 3", Description = "Third example", CreatedAt = DateTime.Now.AddDays(-1) }
            };
            
            _cache = cacheService ?? new CacheService<List<ExampleModel>>(TimeSpan.FromMinutes(5), new Logger());
            _logger = logger ?? new Logger();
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
            const string cacheKey = "all_examples";
            
            var cachedResult = _cache.Get(cacheKey);
            if (cachedResult != null)
            {
                _logger.LogDebug("Retrieved examples from cache");
                return cachedResult;
            }

            // Simulate async operation
            await Task.Delay(100);
            
            lock (_lockObject)
            {
                var result = _examples.Where(e => e.IsActive).ToList();
                _cache.Set(cacheKey, result);
                _logger.LogDebug("Retrieved examples from database and cached");
                return result;
            }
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
            
            // Invalidate cache after adding new item
            _cache.Remove("all_examples");
            _logger.LogInfo($"Created new example with ID {example.Id}");
            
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
            
            // Invalidate cache after updating item
            _cache.Remove("all_examples");
            _logger.LogInfo($"Updated example with ID {id}");
            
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
            
            // Invalidate cache after deleting item
            _cache.Remove("all_examples");
            _logger.LogInfo($"Deleted example with ID {id}");
            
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
        
        /// <summary>
        /// Gets cache statistics
        /// </summary>
        /// <returns>Cache statistics</returns>
        public CacheStatistics GetCacheStatistics()
        {
            return _cache.GetStatistics();
        }
        
        /// <summary>
        /// Clears the cache
        /// </summary>
        public void ClearCache()
        {
            _cache.Clear();
            _logger.LogInfo("Cache cleared manually");
        }
    }
}