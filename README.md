# CodeRiskAsistant

CodeRiskAsistant is a code analysis platform that allows users to upload software projects as ZIP files and analyze their source code.

## Technologies

- C# / .NET 8 Web API
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- Python / FastAPI (CodeRiskAI analysis service)
- Swagger / OpenAPI

## Project Structure

- `src/web.api`: ASP.NET Core Web API and HTTP endpoints
- `src/Application`: Application logic, commands, queries and handlers
- `src/Domain`: Domain entities
- `src/Infrastructure`: Database access and external service integrations

## Requirements

- .NET 8 SDK
- PostgreSQL
- Python environment for the CodeRiskAI analysis service

## Configuration

Configure the required environment variables and application settings locally before running the project.

Do not commit API keys, database passwords, JWT secrets or other credentials.

The Python analysis service must be running for ZIP project analysis.

## API Documentation

When running in Development mode, Swagger UI is available through the Web API's Swagger endpoint.

