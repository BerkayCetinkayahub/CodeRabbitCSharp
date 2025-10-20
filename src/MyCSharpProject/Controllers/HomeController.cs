using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyCSharpProject.Services;
using MyCSharpProject.Models;

namespace MyCSharpProject.Controllers
{
    /// <summary>
    /// Controller for handling home page and basic operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly ExampleService _exampleService;
        
        /// <summary>
        /// Initializes a new instance of the HomeController class
        /// </summary>
        /// <param name="exampleService">The example service</param>
        public HomeController(ExampleService exampleService)
        {
            _exampleService = exampleService ?? throw new ArgumentNullException(nameof(exampleService));
        }
        
        /// <summary>
        /// Gets the home page with basic example data
        /// </summary>
        /// <returns>Basic example data</returns>
        [HttpGet]
        public IActionResult Index()
        {
            var exampleData = _exampleService.GetExampleData();
            return Ok(new { Message = "Welcome to MyCSharpProject API", Examples = exampleData });
        }
        
        /// <summary>
        /// Gets all examples
        /// </summary>
        /// <returns>List of all examples</returns>
        [HttpGet("examples")]
        public async Task<IActionResult> GetAllExamples()
        {
            try
            {
                var examples = await _exampleService.GetAllExamplesAsync();
                return Ok(examples);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
        
        /// <summary>
        /// Gets an example by ID
        /// </summary>
        /// <param name="id">The example ID</param>
        /// <returns>The example or not found</returns>
        [HttpGet("examples/{id}")]
        public async Task<IActionResult> GetExample(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Error = "Invalid ID provided" });
            }
            
            try
            {
                var example = await _exampleService.GetExampleByIdAsync(id);
                if (example == null)
                {
                    return NotFound(new { Error = "Example not found" });
                }
                
                return Ok(example);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
        
        /// <summary>
        /// Creates a new example
        /// </summary>
        /// <param name="example">The example to create</param>
        /// <returns>The created example</returns>
        [HttpPost("examples")]
        public async Task<IActionResult> CreateExample([FromBody] ExampleModel example)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            try
            {
                var createdExample = await _exampleService.CreateExampleAsync(example);
                if (createdExample == null)
                {
                    return BadRequest(new { Error = "Failed to create example. ID might already exist or validation failed." });
                }
                
                return CreatedAtAction(nameof(GetExample), new { id = createdExample.Id }, createdExample);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
        
        /// <summary>
        /// Updates an existing example
        /// </summary>
        /// <param name="id">The example ID</param>
        /// <param name="example">The updated example data</param>
        /// <returns>Success or error message</returns>
        [HttpPut("examples/{id}")]
        public async Task<IActionResult> UpdateExample(int id, [FromBody] ExampleModel example)
        {
            if (id <= 0)
            {
                return BadRequest(new { Error = "Invalid ID provided" });
            }
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            try
            {
                var success = await _exampleService.UpdateExampleAsync(id, example);
                if (!success)
                {
                    return NotFound(new { Error = "Example not found or update failed" });
                }
                
                return Ok(new { Message = "Example updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
        
        /// <summary>
        /// Deletes an example
        /// </summary>
        /// <param name="id">The example ID</param>
        /// <returns>Success or error message</returns>
        [HttpDelete("examples/{id}")]
        public async Task<IActionResult> DeleteExample(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Error = "Invalid ID provided" });
            }
            
            try
            {
                var success = await _exampleService.DeleteExampleAsync(id);
                if (!success)
                {
                    return NotFound(new { Error = "Example not found" });
                }
                
                return Ok(new { Message = "Example deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
        
        /// <summary>
        /// Searches examples by term
        /// </summary>
        /// <param name="searchTerm">The search term</param>
        /// <returns>Matching examples</returns>
        [HttpGet("examples/search")]
        public async Task<IActionResult> SearchExamples([FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest(new { Error = "Search term cannot be empty" });
            }
            
            try
            {
                var examples = await _exampleService.SearchExamplesAsync(searchTerm);
                return Ok(examples);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
        
        /// <summary>
        /// Gets cache statistics
        /// </summary>
        /// <returns>Cache statistics</returns>
        [HttpGet("cache/statistics")]
        public IActionResult GetCacheStatistics()
        {
            try
            {
                var statistics = _exampleService.GetCacheStatistics();
                return Ok(new 
                { 
                    Message = "Cache statistics retrieved successfully",
                    Statistics = statistics 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
        
        /// <summary>
        /// Clears the cache
        /// </summary>
        /// <returns>Success message</returns>
        [HttpPost("cache/clear")]
        public IActionResult ClearCache()
        {
            try
            {
                _exampleService.ClearCache();
                return Ok(new { Message = "Cache cleared successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = "Internal server error", Message = ex.Message });
            }
        }
    }
}