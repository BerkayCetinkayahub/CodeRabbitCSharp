# MyCSharpProject

A comprehensive C# console application demonstrating modern C# practices, clean architecture, and comprehensive testing.

## Features

- **Clean Architecture**: Well-structured project with separation of concerns
- **Models**: Data models with validation attributes and business logic
- **Services**: Business logic layer with async operations
- **Controllers**: API controllers with comprehensive error handling
- **Utilities**: Helper classes for logging and validation
- **Unit Tests**: Comprehensive test coverage using NUnit
- **Documentation**: XML documentation for all public members

## Project Structure

```
src/
├── MyCSharpProject/
│   ├── Controllers/          # API controllers
│   ├── Models/              # Data models
│   ├── Services/            # Business logic
│   ├── Utilities/           # Helper classes
│   └── Program.cs           # Main application entry point
└── MyCSharpProject.Tests/   # Unit tests
    └── UnitTests.cs
```

## Components

### Models
- `ExampleModel`: A comprehensive model with validation attributes, business logic methods, and proper documentation

### Services
- `ExampleService`: Service class handling CRUD operations with async/await patterns, error handling, data validation, and caching
- `CacheService<T>`: Generic in-memory cache service with expiration and statistics

### Controllers
- `HomeController`: RESTful API controller with comprehensive endpoints for CRUD operations and cache management

### Utilities
- `Logger`: Simple logging utility for application logging
- `ValidationHelper`: Static helper class for various validation operations

### Configuration
- `AppSettings`: Application configuration settings with validation
- `RateLimitSettings`: Rate limiting configuration

### Extensions
- `StringExtensions`: Extension methods for string operations including validation, formatting, and transformation

## Getting Started

### Prerequisites
- .NET 6.0 or later
- Visual Studio 2022 or VS Code

### Running the Application
1. Clone the repository
2. Navigate to the project directory
3. Run the application:
   ```bash
   dotnet run --project src/MyCSharpProject
   ```

### Running Tests
```bash
dotnet test
```

## API Endpoints

The application provides the following API endpoints:

- `GET /api/home` - Welcome message with example data
- `GET /api/home/examples` - Get all examples
- `GET /api/home/examples/{id}` - Get example by ID
- `POST /api/home/examples` - Create new example
- `PUT /api/home/examples/{id}` - Update existing example
- `DELETE /api/home/examples/{id}` - Delete example
- `GET /api/home/examples/search?searchTerm={term}` - Search examples
- `GET /api/home/cache/statistics` - Get cache statistics
- `POST /api/home/cache/clear` - Clear cache

## Code Quality Features

This project demonstrates several code quality practices:

- **XML Documentation**: All public members are documented
- **Async/Await**: Proper async programming patterns
- **Error Handling**: Comprehensive exception handling
- **Validation**: Input validation at multiple levels
- **Unit Testing**: Comprehensive test coverage
- **Clean Code**: SOLID principles and clean architecture
- **Logging**: Structured logging throughout the application
- **Caching**: In-memory caching with expiration and statistics
- **Extension Methods**: Reusable utility methods for common operations
- **Configuration Management**: Structured configuration with validation

## Testing

The project includes comprehensive unit tests covering:
- Service layer functionality
- Model validation
- Edge cases and error conditions
- Async operations

## Future Enhancements

Potential improvements for CodeRabbit analysis:
- Add dependency injection
- Implement repository pattern
- Add integration tests
- Add configuration management
- Implement caching
- Add authentication/authorization
- Add API versioning
- Implement health checks

## Contributing

Feel free to submit issues or pull requests for improvements or bug fixes.