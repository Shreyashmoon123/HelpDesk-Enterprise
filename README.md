# HelpDesk Enterprise

An enterprise Support Ticket Management System built with **.NET 10 ASP.NET Core Web API (Clean Architecture)**, **Entity Framework Core 10**, **SQL Server**, **SignalR**, and **Angular 22**.

---

## Technology Stack

### Backend (`HelpDesk.Backend`)
- **.NET 10** ASP.NET Core Web API
- **Clean Architecture** (4 projects: `Domain`, `Application`, `Infrastructure`, `API`)
- **Entity Framework Core 10** & **SQL Server**
- **JWT Bearer Authentication** with rotating refresh tokens
- **Role & Permission-Based Authorization** (`PermissionPolicyProvider`, `PermissionAuthorizationHandler`)
- **FluentValidation** (via `FluentValidationActionFilter`)
- **Serilog** (console & rolling daily file logging)
- **SignalR** (`/hubs/notifications` real-time notification hub)
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`)

### Frontend (`HelpDesk.Frontend`)
- **Angular 22** (Standalone Components, lazy-loaded routes, Signals)
- **TypeScript 6** & **RxJS**
- **Reactive Forms**
- **SCSS**, **Bootstrap 5.3**, and **Bootstrap Icons**
- **Chart.js** with **ng2-charts**
- **@microsoft/signalr** client
- Angular dev server proxy (`proxy.conf.json`) for seamless local development

---

## Key Features

### Authentication & Security
- User login with JWT access token and rotating refresh token flow
- Automatic single-flight token refresh interceptor and logout revocation
- Route guards protecting authenticated workspace routes
- Dynamic role and permission authorization policies on backend endpoints

### Operations & Service Desk
- **Dashboard:** KPI summary cards (Total, Open, In Progress, Resolved, SLA Breached), monthly ticket trend line chart, status doughnut chart, priority bar chart, recent tickets table, and agent workload statistics
- **Ticket Management:** Ticket listing with search, status/priority/SLA filtering, pagination, creation, assignment, priority updates, workflow-validated status transitions, and full history timeline
- **Comments & Attachments:** Public and internal agent comments, plus multipart file attachment uploads (`.pdf`, `.png`, `.jpg`, `.jpeg`, `.doc`, `.docx`, `.txt`, `.xlsx`, up to 10 MB)
- **Notifications:** Notification center, header dropdown, mark read / mark all read, and SignalR real-time listener (`ReceiveNotification`)
- **SLA Policies:** Priority-mapped response and resolution targets with automatic deadline and breach calculation on tickets
- **Knowledge Base:** Published article search/category filtering, author drafts (`my-articles`), create/edit/publish/delete workflow
- **Reports:** Filterable ticket reports and UTF-8 CSV export
- **Audit Logs:** Filterable security/activity audit log viewer
- **System Settings:** Key-value system configuration, ticket categories CRUD, and roles & permissions overview

### Organization Management
- **Users:** User listing, search, department filtering, account creation, and user details with role lookup
- **Departments:** Department listing, search, and creation
- **Teams:** Team CRUD, activation toggle, and member management with team lead assignment

---

## Project Structure

```text
HelpDesk/
├── HelpDesk.sln
├── HelpDesk.Backend/
│   ├── HelpDesk.slnx
│   ├── HelpDesk.Domain/            # Entities and enums (no external dependencies)
│   ├── HelpDesk.Application/       # DTOs, interfaces, services, FluentValidation validators
│   ├── HelpDesk.Infrastructure/    # EF Core DbContext, configurations, migrations, repositories, JWT & file storage
│   └── HelpDesk.API/               # Controllers, authorization handlers, middleware, filters, SignalR hub
└── HelpDesk.Frontend/
    ├── proxy.conf.json             # Dev server proxy to http://localhost:5181
    └── src/app/
        ├── core/                   # Auth/API/SignalR/Toast services, guards, HTTP interceptor
        ├── layout/                 # Main layout shell, collapsible dark sidebar, header
        ├── shared/                 # Reusable components, TypeScript models, pipes, utilities
        └── features/               # Lazy-loaded feature modules (separate .ts/.html/.scss files)
```

---

## Local Setup Instructions

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- SQL Server / SQL Server Express
- [Node.js](https://nodejs.org/) (v22+ recommended) and npm

### 1. Backend Setup (`HelpDesk.Backend`)

1. Navigate to the API project:
   ```powershell
   cd HelpDesk.Backend\HelpDesk.API
   ```
2. Configure your **JWT secret key** using .NET User Secrets (never commit secrets to Git):
   ```powershell
   dotnet user-secrets set "Jwt:SecretKey" "<your-strong-secret-key-at-least-32-chars>"
   ```
3. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` (or via User Secrets) to match your local SQL Server instance if needed.
4. Apply existing EF Core migrations:
   ```powershell
   cd ..
   dotnet ef database update --project HelpDesk.Infrastructure --startup-project HelpDesk.API
   ```
5. Build and run the API:
   ```powershell
   dotnet build HelpDesk.slnx
   dotnet run --project HelpDesk.API
   ```
   - API base URL: `http://localhost:5181/api`
   - SignalR hub: `http://localhost:5181/hubs/notifications`
   - Swagger UI (Development): `http://localhost:5181/swagger`

### 2. Frontend Setup (`HelpDesk.Frontend`)

1. Install dependencies:
   ```powershell
   cd HelpDesk.Frontend
   npm install
   ```
2. Run the development server (automatically proxies `/api` and `/hubs` via `proxy.conf.json`):
   ```powershell
   npm start
   ```
   Open `http://localhost:4200` in your browser.
3. Build for production:
   ```powershell
   npx ng build
   ```

---

## API Overview

| Module | Base Route | Notes |
| --- | --- | --- |
| Auth | `/api/Auth` | `POST login`, `refresh`, `logout` |
| Dashboard | `/api/Dashboard` | Summary, status/priority stats, agent workload, monthly trends, recent tickets (`Reports.View`) |
| Tickets | `/api/Tickets` | CRUD, status/assignment/priority patches, history |
| Comments | `/api/Tickets/{ticketId}/comments` | List & add public/internal comments |
| Attachments | `/api/Tickets/{ticketId}/attachments` | List & multipart file upload |
| Users | `/api/Users` | List, get by ID, create |
| Departments | `/api/Departments` | List, create |
| Teams | `/api/Teams` | CRUD & team member management (`Teams.Manage`) |
| Ticket Categories | `/api/TicketCategories` | CRUD (`Categories.Manage`) |
| SLA Policies | `/api/SlaPolicies` | CRUD & deactivate (`SlaPolicies.Manage`) |
| Knowledge Base | `/api/KnowledgeBase` | Published list, my articles, CRUD, publish (`KnowledgeBase.*`) |
| Notifications | `/api/Notifications` | List, mark read, mark all read (`[Authorize]`) |
| Reports | `/api/Reports` | Filtered ticket report & CSV export (`Reports.View`) |
| Audit Logs | `/api/AuditLogs` | Filtered audit log viewer (`Roles.Manage`) |
| Roles & Permissions | `/api/Roles`, `/api/Permissions` | Role & permission management (`Roles.Manage`) |
| System Settings | `/api/SystemSettings` | Get all, get by key, upsert by key (`Roles.Manage`) |

---

## Known Notes
- For direct cross-origin access in production (without the Angular dev proxy) and WebSocket authentication with `?access_token=`, configure CORS (`AddCors`/`UseCors`) and `JwtBearerEvents.OnMessageReceived` on the API.
- The `RolesController` user-role assignment routes currently have swapped `(roleId, userId)` arguments when calling `IRoleService`; the frontend keeps role assignments read-only until resolved.

---

## Deployment Roadmap (Planned)
The following items are **planned** and not yet implemented in this repository:
- **Dockerfiles** for `HelpDesk.API` and `HelpDesk.Frontend` (Nginx)
- **Docker Compose** orchestration with SQL Server container and environment-variable configuration
- CI/CD build and test workflow (GitHub Actions)
- Automated unit and integration test suites
