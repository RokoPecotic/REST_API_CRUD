# ASP.NET Core Web API | SQLite | Layered Architecture | DTO Mapping | Custom Validation
This project is a backend REST API built with ASP.NET Core for managing city data, including city name, mayor, residents, climate, and creation date.  
It provides full CRUD functionality and is designed using a layered architecture to ensure maintainability and scalability.

The API is intended to be consumed by a separate frontend application.


##  Features

- Full CRUD operations for city records  
- Layered architecture (Controller → Logic (Service) → Repository → Database  
          → DTOs ↔ Domain Models)
- Configuration-based validation using the Options pattern  
- Centralized error handling via custom action filters  
- SQLite database integration  
- DTO mapping for secure and consistent API responses  
- CORS enabled for frontend integration  
- Swagger UI for API testing and documentation  


##  Technologies Used

- C# / .NET  
- ASP.NET Core Web API  
- SQLite (Microsoft.Data.Sqlite)  
- Dependency Injection  
- Options Pattern (Configuration Binding)  
- RESTful API Design  
- Swagger / OpenAPI  
