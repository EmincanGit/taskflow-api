# TaskFlow API

TaskFlow API is a small REST API for tracking operational tasks such as customer support follow-ups, issue checks, and internal task updates.

The project is built with .NET Web API, Entity Framework Core, and SQL Server. It uses a layered structure with separate Controller, Service, Repository, DTO, Entity, and Data Access responsibilities.

## Technologies

* .NET 10 Web API
* ASP.NET Core Controllers
* Entity Framework Core
* SQL Server
* EF Core Migrations
* Repository Pattern
* Service Layer
* DTO-based request and response models
* Data validation with Data Annotations

## Project Structure

```text
TaskFlow.Api
├── Controllers
│   └── TodosController.cs
├── Data
│   └── AppDbContext.cs
├── DTOs
│   ├── CreateTodoRequest.cs
│   ├── TodoResponse.cs
│   └── UpdateTodoRequest.cs
├── Entities
│   └── TodoItem.cs
├── Migrations
├── Repositories
│   ├── ITodoRepository.cs
│   └── TodoRepository.cs
├── Services
│   ├── ITodoService.cs
│   └── TodoService.cs
├── Program.cs
└── appsettings.json
```

## Features

* Create a new task
* List all tasks
* Get a task by id
* Update an existing task
* Delete a task
* Validate incoming request data
* Store task data in SQL Server
* Manage database schema changes with EF Core migrations

## API Endpoints

| Method | Endpoint          | Description              |
| ------ | ----------------- | ------------------------ |
| GET    | `/api/todos`      | Lists all tasks          |
| GET    | `/api/todos/{id}` | Gets a task by id        |
| POST   | `/api/todos`      | Creates a new task       |
| PUT    | `/api/todos/{id}` | Updates an existing task |
| DELETE | `/api/todos/{id}` | Deletes a task           |

## Example Create Request

```http
POST /api/todos
Content-Type: application/json
```

```json
{
  "title": "Check login issue",
  "description": "Review the customer report and update the ticket after testing the login flow",
  "dueDate": "2026-06-30"
}
```

## Example Update Request

```http
PUT /api/todos/1
Content-Type: application/json
```

```json
{
  "title": "Check login issue",
  "description": "Login flow was tested and the ticket was updated with the resolution details",
  "isCompleted": true,
  "dueDate": "2026-06-30"
}
```

## Validation

The API validates incoming request models before processing them.

For example, `title` is required and has a maximum length limit. If an invalid request is sent, the API returns `400 Bad Request`.

Example invalid request:

```json
{
  "title": "",
  "description": "Missing title test",
  "dueDate": "2026-06-30"
}
```

Example validation response:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400
}
```

## Database Configuration

The project uses SQL Server with Entity Framework Core.

Example local connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TaskFlowDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Change the server name if your SQL Server instance is different.

## Running the Project

Restore and build the project:

```bash
dotnet build
```

Apply migrations:

```bash
dotnet ef database update
```

Run the API:

```bash
dotnet run
```

Default local URL:

```text
http://localhost:5126
```

Test endpoint:

```text
http://localhost:5126/api/todos
```

## Example Curl Commands

Create a task:

```bash
curl -X POST http://localhost:5126/api/todos -H "Content-Type: application/json" -d "{\"title\":\"Check login issue\",\"description\":\"Review the customer report and update the ticket after testing the login flow\",\"dueDate\":\"2026-06-30\"}"
```

List tasks:

```bash
curl http://localhost:5126/api/todos
```

Update a task:

```bash
curl -X PUT http://localhost:5126/api/todos/1 -H "Content-Type: application/json" -d "{\"title\":\"Check login issue\",\"description\":\"Login flow was tested and the ticket was updated with the resolution details\",\"isCompleted\":true,\"dueDate\":\"2026-06-30\"}"
```

Delete a task:

```bash
curl -X DELETE http://localhost:5126/api/todos/1
```

## Notes

This project focuses on the basic structure of a backend API:

* Controller layer handles HTTP requests and responses.
* Service layer manages business flow and DTO/entity mapping.
* Repository layer handles database operations.
* Entity Framework Core maps C# entities to SQL Server tables.
* DTOs are used to separate API request/response models from database entities.
