# Hostel Maintenance Request Management System

A full-stack web application developed to manage and track hostel maintenance requests. The system allows users to create, view, update, and delete maintenance requests through a simple and responsive dashboard.

## Technologies Used

### Frontend
- Angular 22
- TypeScript
- HTML5
- CSS3
- pnpm

### Backend
- ASP.NET Core Web API
- C#
- .NET 10
- Entity Framework Core

### Database
- PostgreSQL 17
- Npgsql
- EF Core Migrations

### Development Tools
- Visual Studio Code
- Docker Desktop
- pgAdmin 4
- Postman
- Git and GitHub

## Features

- Create new hostel maintenance requests.
- View all maintenance requests.
- Update existing requests.
- Delete maintenance requests.
- Unique Request Code validation.
- Required field validation.
- Manage request statuses:
  - Pending
  - In Progress
  - Completed
- Dashboard displaying total requests and status counts.
- PostgreSQL database integration.
- Database persistence using Docker volumes.
- Responsive user interface.

## Project Structure

```text
HostelMaintenanceManagement/
│
├── frontend/
│   └── hostel-maintenance-ui/
│       └── src/
│           └── app/
│               ├── models/
│               ├── services/
│               ├── maintenance/
│               ├── app.ts
│               ├── app.html
│               └── app.routes.ts
│
├── backend/
│   └── HostelMaintenance.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── Models/
│       ├── Migrations/
│       ├── Program.cs
│       └── appsettings.json
│
├── database/
├── docker-compose.yml
├── .env.example
├── .gitignore
├── global.json
└── README.md
```

## Prerequisites

Install the following tools before running the project:

- Node.js
- pnpm
- .NET 10 SDK
- Docker Desktop
- pgAdmin 4 (optional)

## Installation and Setup

### 1. Clone the Repository

```bash
git clone <your-github-repository-url>
cd HostelMaintenanceManagement
```

### 2. Configure Environment Variables

Create a local `.env` file using the example file.

For Windows Command Prompt:

```cmd
copy .env.example .env
```

Update the database username, database name, and password in `.env` as required.

### 3. Start PostgreSQL Database

Run this command from the project root directory:

```bash
docker compose up -d
```

Verify the running container:

```bash
docker ps
```

### 4. Run the Backend

Open a terminal:

```bash
cd backend/HostelMaintenance.Api
dotnet restore
dotnet ef database update
dotnet run
```

Backend API:

```text
http://localhost:5125
```

If the Entity Framework CLI is not installed:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
```

### 5. Run the Frontend

Open another terminal:

```bash
cd frontend/hostel-maintenance-ui
pnpm install
pnpm start
```

Open the application:

```text
http://localhost:4200
```

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/MaintenanceRequests` | Get all requests |
| GET | `/api/MaintenanceRequests/{id}` | Get request by ID |
| POST | `/api/MaintenanceRequests` | Create a request |
| PUT | `/api/MaintenanceRequests/{id}` | Update a request |
| DELETE | `/api/MaintenanceRequests/{id}` | Delete a request |

## Database Design

### MaintenanceRequests Table

| Column | Description |
|---|---|
| Id | Primary key |
| RequestCode | Unique request identifier |
| StudentName | Name of the student |
| RoomNumber | Hostel room number |
| Issue | Maintenance issue description |
| Status | Current request status |
| CreatedAt | Request creation date and time |

**Validation:** RequestCode must be unique. Other fields can contain repeated values.

Entity Framework Core Migrations are used to create and update the database schema.

## Testing

The following functionalities have been manually tested:

- Create maintenance requests.
- View maintenance requests.
- Edit and update requests.
- Delete requests.
- Duplicate Request Code validation.
- Required field validation.
- Database persistence after Docker container restart.
- Responsive UI testing.

## Future Enhancements

- Student and administrator login.
- Priority-based maintenance management.
- Image uploads for maintenance issues.
- Email or notification alerts.
- Advanced dashboard and analytics.

## Security

- Do not upload `.env` files to GitHub.
- Keep database credentials private.
- Use `.env.example` to share the required environment variable names without exposing passwords.

## Author

Thillai Nathan  
B.Tech – Artificial Intelligence and Machine Learning
