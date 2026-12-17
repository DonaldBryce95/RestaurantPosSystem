# Restaurant POS System

A full-stack restaurant point-of-sale system built with .NET 10 and React.

The application manages everyday restaurant operations, including table assignments, customer orders, menu items, inventory, and kitchen and bar workflows.

This project was built to practise and demonstrate backend development, REST API design, database management, authentication, asynchronous messaging, real-time communication, frontend integration, and automated testing.

## Features

- Authentication and authorization

- JWT-based authentication

- Role-based access for Admin, Waiter, Chef, and Bartender.

- Admin can create employee accounts.

- Role-based frontend navigation and access.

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

- Manage menu categories.

- Mark menu items as available or unavailable.

## Inventory management

- Manage inventory stock.

- Check stock availability when adding items to orders.

- Deduct stock when kitchen or bar items are marked ready.

- Handle concurrent inventory updates.

## Kitchen and bar workflows

- Separate food and drink preparation workflows.

- RabbitMQ and MassTransit for asynchronous messaging.

- Track items through preparation and completion.

- Real-time updates using SignalR.

- Kitchen and bar views receive updates without relying on periodic polling.

## Administration

- Admin dashboard.

- Category management.

- Inventory management.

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

- SignalR

### Frontend

- React 19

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

### Development and Infrastructure

- Visual Studio

- Visual Studio Code

- Git and GitHub

- Docker Desktop

- Docker Compose

- GitHub Actions

## Project Structure

```
RestaurantPosSystem/
│
├── .github/
├── restaurant-pos-client/
├── RestaurantPosSystem.Api/
├── RestaurantPosSystem.Application/
├── RestaurantPosSystem.Domain/
├── RestaurantPosSystem.Infrastructure/
├── Tests/
│
├── .dockerignore
├── .env.example
├── .gitignore
├── docker-compose.yml
├── Dockerfile
├── README.md
└── RestaurantPosSystem.slnx
```

## Local Setup

### Prerequisites

- .NET 10 SDK

- Node.js and npm

- SQL Server (local installation or Docker)

- Docker Desktop

RabbitMQ is used for messaging and runs through Docker.

### 1. Clone the repository

```powershell
git clone https://github.com/DonaldBryce95/RestaurantPosSystem.git
cd RestaurantPosSystem
```

### 2. Configure User Secrets

The API uses .NET User Secrets to store sensitive configuration during local development.

From the solution root, run:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-sql-server-connection-string>" --project RestaurantPosSystem.Api
```

```powershell
dotnet user-secrets set "Jwt:Key" "<your-strong-signing-key>" --project RestaurantPosSystem.Api
```

```powershell
dotnet user-secrets set "SeedAdmin:Email" "<your-admin-email>" --project RestaurantPosSystem.Api
```

```powershell
dotnet user-secrets set "SeedAdmin:Password" "<your-admin-password>" --project RestaurantPosSystem.Api
```

Replace the placeholder values with your own configuration.

The application creates the initial administrator account and required roles when the API starts outside the Testing environment.

### 3. Apply database migrations

From the solution root:

```powershell
dotnet ef database update --project RestaurantPosSystem.Infrastructure --startup-project RestaurantPosSystem.Api
```

### 4. Start RabbitMQ

Start RabbitMQ using Docker.

The application expects RabbitMQ to be available locally on:

AMQP: localhost:5672

Management dashboard: http://localhost:15672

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

#### Frontend commands

Run these from the restaurant-pos-client directory:

```powershell
npm run build
npm run lint
npm run preview
```

## Docker

The application can be run using Docker Compose. This starts the complete application stack:

- ASP.NET Core API

- SQL Server

- RabbitMQ

- React frontend

### Prerequisites

- Docker Desktop installed and running.

### 1. Configure environment variables

Create a .env file in the repository root, alongside the Docker Compose file.

Add the following variables:

```env
SA_PASSWORD=YourStrongSqlServerPassword123!
RABBITMQ_USER=your-rabbitmq-username
RABBITMQ_PASSWORD=your-rabbitmq-password
JWT_KEY=your-strong-jwt-signing-key-at-least-32-characters
SEED_ADMIN_EMAIL=admin@example.com
SEED_ADMIN_PASSWORD=YourStrongAdminPassword123!
```

Replace the example values with your own secure credentials.

Do not commit your .env file to Git.

### 2. Build and start the application

From the repository root, run:

```powershell
docker compose up --build -d
```

Docker Compose automatically applies any pending Entity Framework Core migrations before starting the API. The API only starts once the migration service has completed successfully.

This builds the API and frontend images, pulls the required service images, and starts the application containers.

### 3. Access the application

Once the containers are healthy, the application is available at:

- React frontend: http://localhost:5173
- API: http://localhost:5056
- API health check: http://localhost:5056/health
- RabbitMQ management: http://localhost:15672

RabbitMQ management credentials are the username and password configured in `.env`.

### 4. Check container status

```powershell
docker compose ps
```

To view application logs:

```powershell
docker compose logs -f
```

### 5. Stop the application

```powershell
docker compose down
```

The SQL Server data is stored in a Docker volume and is preserved when containers are stopped and removed.

To start the application again without rebuilding:

```powershell
docker compose up -d
```

## Testing

The solution includes unit and integration tests.

- Unit tests: Test application services and business logic using xUnit, Moq, and Shouldly.

- Integration tests: Test API endpoints using WebApplicationFactory and an SQLite in-memory database.

- Messaging tests: Test message-driven workflows using the MassTransit Test Harness.

The tests cover key application workflows, including table assignment, order management, kitchen and bar operations, inventory deductions, and order completion.

### Running the tests

From the solution root:

```powershell
dotnet test
```

## Continuous Integration

GitHub Actions is used to automate the build and test process.

The CI pipeline helps verify that changes compile successfully and that the automated test suite passes.

## Future Improvements

- Reliability: Explore additional transaction handling and messaging patterns such as the transactional outbox and idempotent message processing.

- Administration: Expand administrative reporting functionality.

- Cloud deployment: Explore deploying the application to a cloud hosting environment.