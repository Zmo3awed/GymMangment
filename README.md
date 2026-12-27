# GymMangment

A gym management web application built with ASP.NET Core MVC (.NET 9). Staff can manage members, trainers, membership plans, memberships and training sessions from one dashboard.

## Screenshots

### Login

![Login](screenshots/login.png)

### Dashboard

![Dashboard](screenshots/dashboard.png)

### Memberships

![Memberships](screenshots/memberships.png)

### Member details

![Member details](screenshots/member-details.png)

### Add member

![Add member](screenshots/add-member.png)

### Trainers

![Trainers](screenshots/trainers.png)

### Plans

![Plans](screenshots/plans.png)

### Sessions

![Sessions](screenshots/sessions.png)

### Schedule session

![Schedule session](screenshots/schedule-session.png)

## Features

- **Dashboard:** counts of members, trainers, active memberships, active plans, and upcoming, ongoing and completed sessions.
- **Members:** create, view, edit and delete members, with photo upload (PNG/JPG, up to 5 MB).
- **Memberships:** subscribe a member to a plan, or cancel a membership. A new membership starts after the current one ends.
- **Plans:** edit plans and activate or deactivate them.
- **Sessions:** schedule sessions with a trainer (capacity 1–25).
- **Trainers:** manage trainer records.
- **Authentication:** login, account lockout after 4 failed attempts, and password reset by email.

## Business rules

- Members must be at least 16 years old, with a unique email and phone number.
- A member with an active membership cannot be deleted.
- A plan with active or upcoming memberships cannot be edited or deactivated.
- Only sessions that have not started can be edited. Ongoing sessions cannot be deleted.
- A trainer who has sessions cannot be deleted.

## Roles

| Area | Access |
|---|---|
| Dashboard, memberships, sessions, viewing plans | Any signed-in user |
| Members | `Owner`, `SuperAdmin` |
| Trainers, editing plans | `SuperAdmin` |

A `Manager` role is also seeded.

## Tech stack

- ASP.NET Core MVC (.NET 9) with Razor views
- Entity Framework Core 9 and SQL Server
- ASP.NET Core Identity
- AutoMapper
- MailKit (SMTP)

The code is organised as Controllers → Services → Repositories → `GymContext`.

## Project structure

```
GymMangment/
├── Controllers/      MVC controllers
├── Services/         Business logic
├── Repository/       Data access
├── Entityes/         Domain entities
├── Configrations/    EF Core entity configurations
├── Migrations/       Database migrations
├── ViewModels/       View models
├── Views/            Razor views
├── Data/             Seeding
├── EmailHelper/      Email settings and template
└── wwwroot/          Static files and seed JSON
```

## Getting started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/Zmo3awed/GymMangment.git
   cd GymMangment/GymMangment
   ```

2. Check the connection string in `appsettings.json`. The default uses a local SQL Server with Windows authentication:

   ```
   Server=.;Database=Gym_Mangment;Trusted_Connection=True;TrustServerCertificate=True
   ```

3. To enable password reset emails, store your SMTP settings in user secrets:

   ```bash
   dotnet user-secrets set "EmailSetting:From" "you@example.com"
   dotnet user-secrets set "EmailSetting:Password" "your-app-password"
   dotnet user-secrets set "EmailSetting:Host" "smtp.gmail.com"
   dotnet user-secrets set "EmailSetting:Port" "587"
   ```

4. Run the application:

   ```bash
   dotnet run --launch-profile https
   ```

5. Open `https://localhost:7110`.

Pending migrations, plans, roles and demo staff accounts are applied automatically on startup.

### Demo accounts

Sign in with email and password. The development accounts are defined in `Data/UsersAndRoulsSeeding.cs`. Change or remove them before deploying.
