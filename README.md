# TodoFullStack

A to-do list with full CRUD. Learning project.

## Tech stack

- C#, .NET 11, ASP.NET Core Web API
- Onion Architecture, CQRS with MediatR
- Entity Framework Core, MS SQL Server
- Angular, TypeScript, SCSS

## Project structure

- `Backend/Todo.Domain`: the to-do entity
- `Backend/Todo.Application`: commands, queries and handlers
- `Backend/Todo.Infrastructure`: database context and migrations
- `Backend/Todo.API`: controllers and app setup

## How to run

1. Set your SQL Server name in `Backend/Todo.API/appsettings.json`.
2. Open `Backend/TodoApp.slnx` in Visual Studio 2026.
3. In Package Manager Console run:
   `Update-Database -Project Todo.Infrastructure -StartupProject Todo.API`
4. Set `Todo.API` as startup project and press F5.
5. In the `frontend` folder run `npm install` and `npm start`.
   The app opens on http://localhost:4200.

## API

| Method | URL               | What it does   |
| ------ | ----------------- | -------------- |
| GET    | `/api/todos`      | Get all to-dos |
| POST   | `/api/todos`      | Create a to-do |
| PUT    | `/api/todos/{id}` | Update a to-do |
| DELETE | `/api/todos/{id}` | Delete a to-do |

Request examples are in `Backend/Todo.API/Todo.API.http`.
