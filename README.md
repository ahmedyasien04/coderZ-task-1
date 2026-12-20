A RESTful ASP.NET Core Web API built with .NET 10, SQL Server, raw ADO.NET, and Clean Architecture.

Architecture:
Domain: Core entities and business validation rules.
Application: Service interfaces, DTOs, business workflows, and repository abstractions(interfaces).
Infrastructure: ADO.NET data access, dependency injection setup.
API: Controllers, Swagger/OpenAPI documentation, global exception handling and Program.cs.

Features:
Dependency inversion between Application and Infrastructure via scoped DI registrations.
Parameterized SQL Server queries (SqlConnection, SqlCommand).
RESTful status codes (204 No Content, 400 Bad Request, 404 Not Found).
Centralized exception handling mapping validation errors and SQL unique-constraint conflicts.