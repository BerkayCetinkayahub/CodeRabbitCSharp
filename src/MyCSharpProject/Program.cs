using System;
using System.Threading.Tasks;
using MyCSharpProject.Services;
using MyCSharpProject.Models;

namespace MyCSharpProject
{
    /// <summary>
    /// Main program class for the MyCSharpProject application
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main entry point of the application
        /// </summary>
        /// <param name="args">Command line arguments</param>
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== MyCSharpProject Console Application ===");
            Console.WriteLine("Initializing services...");
            
            // Initialize the example service
            var exampleService = new ExampleService();
            
            // Demonstrate the service functionality
            await DemonstrateServiceFunctionality(exampleService);
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        
        /// <summary>
        /// Demonstrates the functionality of the ExampleService
        /// </summary>
        /// <param name="service">The example service to demonstrate</param>
        private static async Task DemonstrateServiceFunctionality(ExampleService service)
        {
            Console.WriteLine("\n--- Demonstrating Service Functionality ---");
            
            // Get all examples
            Console.WriteLine("\n1. Getting all examples:");
            var examples = await service.GetAllExamplesAsync();
            foreach (var example in examples)
            {
                Console.WriteLine($"   - {example}");
            }
            
            // Get a specific example
            Console.WriteLine("\n2. Getting example by ID (1):");
            var specificExample = await service.GetExampleByIdAsync(1);
            if (specificExample != null)
            {
                Console.WriteLine($"   Found: {specificExample}");
            }
            else
            {
                Console.WriteLine("   Example not found");
            }
            
            // Create a new example
            Console.WriteLine("\n3. Creating a new example:");
            var newExample = new ExampleModel
            {
                Id = 4,
                Name = "New Example",
                Description = "This is a newly created example",
                IsActive = true
            };
            
            var createdExample = await service.CreateExampleAsync(newExample);
            if (createdExample != null)
            {
                Console.WriteLine($"   Created: {createdExample}");
            }
            else
            {
                Console.WriteLine("   Failed to create example");
            }
            
            // Search examples
            Console.WriteLine("\n4. Searching for examples containing 'Example':");
            var searchResults = await service.SearchExamplesAsync("Example");
            foreach (var result in searchResults)
            {
                Console.WriteLine($"   Found: {result}");
            }
            
            // Update an example
            Console.WriteLine("\n5. Updating example with ID 2:");
            var updateExample = new ExampleModel
            {
                Id = 2,
                Name = "Updated Example 2",
                Description = "This example has been updated",
                IsActive = true
            };
            
            var updateSuccess = await service.UpdateExampleAsync(2, updateExample);
            if (updateSuccess)
            {
                Console.WriteLine("   Example updated successfully");
                var updatedExample = await service.GetExampleByIdAsync(2);
                Console.WriteLine($"   Updated example: {updatedExample}");
            }
            else
            {
                Console.WriteLine("   Failed to update example");
            }
            
            // Delete an example
            Console.WriteLine("\n6. Deleting example with ID 3:");
            var deleteSuccess = await service.DeleteExampleAsync(3);
            if (deleteSuccess)
            {
                Console.WriteLine("   Example deleted successfully");
            }
            else
            {
                Console.WriteLine("   Failed to delete example");
            }
            
            // Final state
            Console.WriteLine("\n7. Final state of all examples:");
            var finalExamples = await service.GetAllExamplesAsync();
            foreach (var example in finalExamples)
            {
                Console.WriteLine($"   - {example}");
            }
        }
    }
}