# Learn-MediatR

A simple Todo app built to learn MediatR from scratch in ASP.NET Core.

## What I learned

- What MediatR is and why it's useful
- Command — for CUD operations (Create, Update, Delete)
- Query — for Read operations
- Handler — where the actual business logic lives
- CQRS pattern — separating reads and writes
- How MediatR routes requests to the correct Handler automatically

## Tech Stack

- ASP.NET Core Web API
- MediatR
- Entity Framework Core (InMemory)

## Project Structure
Features/
└── Todos/
├── Commands/
│   ├── CreateTodoCommand.cs
│   └── DeleteTodoCommand.cs
└── Queries/
└── GetAllTodosQuery.cs


## How it works

Controller → sends Command/Query via IMediator → MediatR routes to Handler → Handler does the work → returns response
