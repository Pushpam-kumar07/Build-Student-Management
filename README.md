# Student Management REST API

An ASP.NET Core 9 REST API for managing student records. The project uses controllers, a service layer, in-memory storage, request validation, and centralized exception handling.

## Project structure

```text
StudentManagement.Api/
  Contracts/       Request models and validation
  Controllers/     HTTP endpoints and response mapping
  Middleware/      Centralized exception handling
  Models/          Student domain model
  Services/        Student operations and in-memory storage
  Program.cs       Dependency injection and HTTP pipeline
```

## Run

From the workspace root:

```powershell
dotnet run --project .\StudentManagement.Api\StudentManagement.Api.csproj
```

The API uses in-memory storage; student records are cleared when the application stops. In Development, the OpenAPI document is available at `/openapi/v1.json`.

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/students` | List students |
| `GET` | `/api/students/{id}` | Get a student |
| `POST` | `/api/students` | Create a student |
| `PUT` | `/api/students/{id}` | Replace a student's details |
| `DELETE` | `/api/students/{id}` | Delete a student |

Emails must be unique (case-insensitive). Invalid requests return validation details, duplicate emails return `409 Conflict`, and unhandled errors return a sanitized `500` Problem Details response.

Example create request:

```json
{
  "firstName": "Avery",
  "lastName": "Nguyen",
  "email": "avery.nguyen@example.edu",
  "dateOfBirth": "2005-04-12",
  "course": "Computer Science"
}
```
