using System;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using MyCSharpProject.Services;
using MyCSharpProject.Models;

namespace MyCSharpProject.Tests
{
    /// <summary>
    /// Unit tests for the ExampleService class
    /// </summary>
    [TestFixture]
    public class ExampleServiceTests
    {
        private ExampleService _exampleService;

        /// <summary>
        /// Sets up the test fixture before each test
        /// </summary>
        [SetUp]
        public void Setup()
        {
            _exampleService = new ExampleService();
        }

        /// <summary>
        /// Tests that GetExampleData returns the expected list of example names
        /// </summary>
        [Test]
        public void GetExampleData_ReturnsExpectedData()
        {
            // Act
            var result = _exampleService.GetExampleData();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result, Contains.Item("Example 1"));
            Assert.That(result, Contains.Item("Example 2"));
            Assert.That(result, Contains.Item("Example 3"));
        }

        /// <summary>
        /// Tests that GetAllExamplesAsync returns all active examples
        /// </summary>
        [Test]
        public async Task GetAllExamplesAsync_ReturnsAllActiveExamples()
        {
            // Act
            var result = await _exampleService.GetAllExamplesAsync();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result.All(e => e.IsActive), Is.True);
        }

        /// <summary>
        /// Tests that GetExampleByIdAsync returns the correct example
        /// </summary>
        [Test]
        public async Task GetExampleByIdAsync_WithValidId_ReturnsExample()
        {
            // Act
            var result = await _exampleService.GetExampleByIdAsync(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(1));
            Assert.That(result.Name, Is.EqualTo("Example 1"));
        }

        /// <summary>
        /// Tests that GetExampleByIdAsync returns null for invalid ID
        /// </summary>
        [Test]
        public async Task GetExampleByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Act
            var result = await _exampleService.GetExampleByIdAsync(999);

            // Assert
            Assert.That(result, Is.Null);
        }

        /// <summary>
        /// Tests that CreateExampleAsync creates a valid example
        /// </summary>
        [Test]
        public async Task CreateExampleAsync_WithValidExample_ReturnsCreatedExample()
        {
            // Arrange
            var newExample = new ExampleModel
            {
                Id = 100,
                Name = "Test Example",
                Description = "Test Description",
                IsActive = true
            };

            // Act
            var result = await _exampleService.CreateExampleAsync(newExample);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(100));
            Assert.That(result.Name, Is.EqualTo("Test Example"));
            Assert.That(result.CreatedAt, Is.Not.EqualTo(DateTime.MinValue));
        }

        /// <summary>
        /// Tests that CreateExampleAsync returns null for invalid example
        /// </summary>
        [Test]
        public async Task CreateExampleAsync_WithInvalidExample_ReturnsNull()
        {
            // Arrange
            var invalidExample = new ExampleModel
            {
                Id = 1, // Already exists
                Name = "", // Invalid name
                Description = "Test Description"
            };

            // Act
            var result = await _exampleService.CreateExampleAsync(invalidExample);

            // Assert
            Assert.That(result, Is.Null);
        }

        /// <summary>
        /// Tests that UpdateExampleAsync updates an existing example
        /// </summary>
        [Test]
        public async Task UpdateExampleAsync_WithValidData_ReturnsTrue()
        {
            // Arrange
            var updatedExample = new ExampleModel
            {
                Id = 2,
                Name = "Updated Example 2",
                Description = "Updated Description",
                IsActive = true
            };

            // Act
            var result = await _exampleService.UpdateExampleAsync(2, updatedExample);

            // Assert
            Assert.That(result, Is.True);
            
            // Verify the update
            var retrievedExample = await _exampleService.GetExampleByIdAsync(2);
            Assert.That(retrievedExample.Name, Is.EqualTo("Updated Example 2"));
            Assert.That(retrievedExample.Description, Is.EqualTo("Updated Description"));
        }

        /// <summary>
        /// Tests that DeleteExampleAsync removes an example
        /// </summary>
        [Test]
        public async Task DeleteExampleAsync_WithValidId_ReturnsTrue()
        {
            // Act
            var result = await _exampleService.DeleteExampleAsync(3);

            // Assert
            Assert.That(result, Is.True);
            
            // Verify deletion
            var deletedExample = await _exampleService.GetExampleByIdAsync(3);
            Assert.That(deletedExample, Is.Null);
        }

        /// <summary>
        /// Tests that SearchExamplesAsync finds matching examples
        /// </summary>
        [Test]
        public async Task SearchExamplesAsync_WithMatchingTerm_ReturnsMatchingExamples()
        {
            // Act
            var result = await _exampleService.SearchExamplesAsync("Example");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.GreaterThan(0));
            Assert.That(result.All(e => e.Name.Contains("Example") || e.Description.Contains("Example")), Is.True);
        }

        /// <summary>
        /// Tests that SearchExamplesAsync returns empty list for non-matching term
        /// </summary>
        [Test]
        public async Task SearchExamplesAsync_WithNonMatchingTerm_ReturnsEmptyList()
        {
            // Act
            var result = await _exampleService.SearchExamplesAsync("NonExistentTerm");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }
    }

    /// <summary>
    /// Unit tests for the ExampleModel class
    /// </summary>
    [TestFixture]
    public class ExampleModelTests
    {
        /// <summary>
        /// Tests that IsValid returns true for valid model
        /// </summary>
        [Test]
        public void IsValid_WithValidModel_ReturnsTrue()
        {
            // Arrange
            var model = new ExampleModel
            {
                Id = 1,
                Name = "Valid Name",
                Description = "Valid Description",
                IsActive = true
            };

            // Act
            var result = model.IsValid();

            // Assert
            Assert.That(result, Is.True);
        }

        /// <summary>
        /// Tests that IsValid returns false for invalid model
        /// </summary>
        [Test]
        public void IsValid_WithInvalidModel_ReturnsFalse()
        {
            // Arrange
            var model = new ExampleModel
            {
                Id = 0, // Invalid ID
                Name = "A", // Too short name
                Description = "Valid Description"
            };

            // Act
            var result = model.IsValid();

            // Assert
            Assert.That(result, Is.False);
        }

        /// <summary>
        /// Tests that ToString returns expected format
        /// </summary>
        [Test]
        public void ToString_ReturnsExpectedFormat()
        {
            // Arrange
            var model = new ExampleModel
            {
                Id = 1,
                Name = "Test Name",
                IsActive = true
            };

            // Act
            var result = model.ToString();

            // Assert
            Assert.That(result, Is.EqualTo("ExampleModel: Id=1, Name=Test Name, Active=True"));
        }
    }
}