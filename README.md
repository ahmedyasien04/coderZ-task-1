A RESTful ASP.NET Core Web API built with .NET 10, SQL Server, raw ADO.NET, and Clean Architecture.

Architecture:
Domain: Core entities, business validation rules, and code level object creation constraints.
Application: Service interfaces(method abstraction), DTOs, business workflows and logic , and repository abstractions(interfaces).
Infrastructure: ADO.NET data access,used a database.sql script to build the tables from the code not ssms, dependency injection setup.
API: Controllers, Swagger/OpenAPI documentation, exception handling and Program.cs.

Features:
Dependency inversion between Application and Infrastructure via scoped DI registrations.
Parameterized SQL Server queries (SqlConnection, SqlCommand).
RESTful status codes (204 No Content, 400 Bad Request, 404 Not Found).
Centralized exception handling mapping validation errors and SQL unique-constraint conflicts.

started with the database->Domain Entities->IRepository Interfaces->Repository Implementation with ADO.NET and hard coded sql queries-> IService Interfaces->Service class and business rules Implementation-> built Controllers and exposed endpoints-> Dependency injection in the infrastructure layer-> Program.cs (project build, DI, Swagger/OpenApi). 

