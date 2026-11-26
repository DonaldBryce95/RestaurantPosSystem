# Restaurant POS System 

A full-stack restaurant point-of-sale system built with .NET 10 and React.

The application is designed to manage everyday restaurant operations, including table assignments, customer orders, menu items, inventory, and kitchen and bar workflows.

This project was built to practise and demonstrate backend development, REST API design, database management, authentication, messaging, frontend integration, and automated testing.

# Features

## Authentication and authorization

- JWT-based authentication.

- Role-based access for Admin, Waiter, Chef, and Bartender.

- Admin can create employee accounts.

## Table management

- View table availability.

- Assign tables and associate them with customer orders.

## Order management

- Create and manage orders.

- Add menu items to orders.

- Track order and item statuses.

- Complete orders and release tables.

## Menu management

- Browse menu categories and items.

- Admin can create and update menu items.

- Mark menu items as available or unavailable.

## Inventory management

- Manage inventory stock.

- Check stock availability when adding items to orders.

- Deduct stock when kitchen or bar items are marked ready.

- Handle concurrent inventory updates.

## Kitchen and bar workflows

- Separate food and drink preparation workflows.

- RabbitMQ and MassTransit messaging.

- Track items through preparation and completion.

## Technology Stack

### Backend

- C#

- .NET 10

- ASP.NET Core Web API

- Entity Framework Core

- SQL Server

- ASP.NET Core Identity

- JWT authentication

- AutoMapper

### Frontend

- React

- TypeScript

- Vite

- React Router

### Messaging

- RabbitMQ

- MassTransit

### Testing

- xUnit

- Moq

- Shouldly

- WebApplicationFactory

- SQLite in-memory database

- MassTransit Test Harness

### Development Tools

- Visual Studio

- Visual Studio Code

- Git

- Docker Desktop

## Project Structure

```text
RestaurantPosSystem/
│
├── RestaurantPosSystem.Api/
│   ├── Controllers/
│   ├── Exceptions/
│   └── Properties/
│
├── RestaurantPosSystem.Application/
│   ├── Dtos/
│   ├── Events/
│   ├── Exceptions/
│   ├── Interfaces/
│   ├── Mappings/
│   └── Services/
│
├── RestaurantPosSystem.Domain/
│   └── Entities/
│
├── RestaurantPosSystem.Infrastructure/
│   ├── Data/
│   ├── Identity/
│   ├── Messaging/
│   ├── Migrations/
│   ├── Repositories/
│   └── Services/
│
├── Tests/
│   └── RestaurantPosSystem.Tests/
│
├── restaurant-pos-client/
│
└── RestaurantPosSystem.slnx
```

## Local Setup

### Prerequisites

Before running the application, make sure you have installed:

- .NET 10 SDK

- Node.js and npm

- SQL Server

- Docker Desktop

RabbitMQ is used for messaging and runs locally in Docker.

### 1. Clone the repository

```powershell
git clone <your-github-repository-url>
cd RestaurantPosSystem
```

### 2. Database configuration

The application uses SQL Server for data storage.

Update the `DefaultConnection` connection string in:

`RestaurantPosSystem.Api/appsettings.json`

Set it to match your local SQL Server instance and database.

Apply the Entity Framework Core migrations from the solution root:

```powershell
dotnet ef database update --project RestaurantPosSystem.Infrastructure --startup-project RestaurantPosSystem.Api
```

### 3. Configure User Secrets

The API uses .NET User Secrets to store sensitive configuration during local development.

From the solution root, run the following commands:

```powershell
dotnet user-secrets set "Jwt:Key" "<your-strong-signing-key>" --project RestaurantPosSystem.Api

dotnet user-secrets set "SeedAdmin:Email" "<your-admin-email>" --project RestaurantPosSystem.Api

dotnet user-secrets set "SeedAdmin:Password" "<your-admin-password>" --project RestaurantPosSystem.Api
```

Replace the placeholder values with your own credentials.

The application creates the initial administrator account and required roles when the API starts outside the Testing environment.

### 4. Start RabbitMQ

Start RabbitMQ using Docker Desktop. The application expects RabbitMQ to be available locally on:

AMQP: `localhost:5672`

Management dashboard: http://localhost:15672

The RabbitMQ management dashboard can be accessed through your browser.

### 5. Run the API

From the solution root:

```powershell
dotnet run --project RestaurantPosSystem.Api
```

The API runs at:

http://localhost:5056

### 6. Run the frontend

Open a separate terminal:

```powershell
cd restaurant-pos-client
npm install
npm run dev
```

The React frontend runs at:

http://localhost:5173

### Frontend commands

Run these commands from the restaurant-pos-client directory:

```powershell
npm run build
npm run lint
npm run preview
```

## Testing

The solution includes unit and integration tests.

- Unit tests: Test application services and business logic using xUnit, Moq, and Shouldly.

- Integration tests: Test API endpoints using WebApplicationFactory and an SQLite in-memory database.

- Messaging tests: Test message-driven workflows using the MassTransit Test Harness.

The tests cover key application workflows, including table assignment, order management, kitchen and bar operations, inventory deductions, and order completion.

### Running the tests

From the solution root, run:

```powershell
dotnet test
```

## Future Improvements

- Docker: Containerize the application services and manage the application stack using Docker Compose.

- CI/CD: Introduce a GitHub Actions pipeline to automate builds and tests.

- Administration: Expand administrative functionality with category, employee, and reporting management.

- Reliability: Explore additional transaction handling and messaging patterns such as the transactional outbox and idempotent message processing.
