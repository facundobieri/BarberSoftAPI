# BarberSoft API

REST API to manage a barbershop: users (barbers and administrators), clients, services and appointments.
It is consumed by a React front end ([BarberSoft-Front](https://github.com/rodrimadrid21/BarberSoft-Front)).

## Tech stack

- ASP.NET Core (.NET 10) Web API
- Entity Framework Core + SQLite
- JWT authentication with role-based authorization
- Passwords stored hashed with `IPasswordHasher<User>`

## Project structure

The solution follows Clean Architecture. Dependencies point inwards: **Domain ← Application ← Infrastructure**, and the API uses Application and Infrastructure.

| Project | Contents |
|---|---|
| `Domain` | Entities (`User`, `Client`, `Service`, `Appointment`) and enums (`UserRole`, `AppointmentStatus`). No dependencies. |
| `Application` | Business rules: services, DTOs, mappings (extension methods), exceptions and the repository/service interfaces. No EF Core or HTTP. |
| `Infrastructure` | `BarberSoftDbContext`, the generic `BaseRepository<T>` and one repository per entity, and the EF Core migrations. |
| `BarberSoft` | The API: controllers, JWT configuration and token generation, global exception handler, `Program.cs`. |

## Requirements

- .NET 10 SDK
- PowerShell (the commands below also work in any shell)

From the repository root, restore the solution and install the EF Core CLI once per machine.

```powershell
dotnet restore BarberSoft.slnx
dotnet tool install --global dotnet-ef --version 10.0.11
```

## Local configuration

Store the JWT secret key for your machine in .NET User Secrets (any text of at least 32 characters). It is never stored in `appsettings.json` or in the repository. The API does not start without it.

```powershell
dotnet user-secrets set "Authentication:SecretForKey" "write-here-a-long-secret-of-at-least-32-characters" --project BarberSoft
```

Create the SQLite database (`BarberSoft/barbersoftdb.db`) by applying the migrations.

```powershell
dotnet ef database update --project Infrastructure --startup-project BarberSoft
```

## Initial SysAdmin

The migrations seed one SysAdmin account (its password is stored hashed), together with sample clients and services:

| Email | Password |
|---|---|
| `sysadmin@barbersoft.com` | `Sysadmin2026!` |

Change the password after the first sign-in with `PUT api/auth/me/password`.

## Run

```powershell
dotnet dev-certs https --trust
dotnet run --project BarberSoft --launch-profile https
```

The API listens on `https://localhost:7284`. OpenAPI is available at [https://localhost:7284/openapi/v1.json](https://localhost:7284/openapi/v1.json).

CORS allows the front end at `http://localhost:5173`.

## Trying the API

`BarberSoft/BarberSoft.http` contains every endpoint, ready to run from Visual Studio, Rider or VS Code (REST Client). Run the login request first and paste the returned token into `@token`.

From PowerShell, with the API running:

```powershell
$account = Get-Credential -Message 'Enter your SysAdmin email and password'
$body = @{
    email = $account.UserName
    password = $account.GetNetworkCredential().Password
} | ConvertTo-Json -Compress
$session = Invoke-RestMethod -Method Post -Uri 'https://localhost:7284/api/auth/login' -ContentType 'application/json' -Body $body
Invoke-RestMethod -Uri 'https://localhost:7284/api/auth/me' -Headers @{ Authorization = "Bearer $($session.token)" }
```

The profile response contains your name, email and the `SysAdmin` role.

### API conventions

- Every endpoint except `POST api/auth/login` requires `Authorization: Bearer <token>`. Tokens expire after 1 hour.
- Errors always have the shape `{ "message": "..." }`.
- Enums travel as text: appointment status `Scheduled | InProgress | Completed | Cancelled`, role `Barber | Admin | SysAdmin`.
- Dates use local time without a time zone, for example `"2026-12-15T10:00:00"`.

### Endpoints

| Resource | Endpoints |
|---|---|
| Auth | `POST api/auth/login` · `GET/PUT api/auth/me` · `PUT api/auth/me/password` |
| Users | `GET api/user` · `GET api/user/{id}` · `POST api/user` (creates a barber) · `POST api/user/privileged` (Admin or SysAdmin) · `PUT/DELETE api/user/{id}` |
| Clients | `GET api/client` (optional `?name=` search) · `GET api/client/{id}` · `POST api/client` · `PUT/DELETE api/client/{id}` |
| Services | `GET api/services` · `GET api/services/{id}` · `POST api/services` · `PUT/DELETE api/services/{id}` |
| Appointments | `GET api/appointments` · `GET api/appointments/{id}` · `POST api/appointments` · `PUT api/appointments/{id}` · `PUT api/appointments/{id}/status` · `DELETE api/appointments/{id}` |

### Roles

| | Barber | Admin | SysAdmin |
|---|---|---|---|
| Appointments | sees, creates, reschedules, completes and cancels **their own** | everything | everything |
| Clients | create and edit | everything | everything |
| Services | view | everything | everything |
| Users | view barbers and admins | manage barbers | manage everyone |

### Appointment rules

- `End` and `TotalAmount` are calculated from the service's duration and price.
- An appointment cannot be in the past or overlap another one of the same barber.
- A scheduled appointment is returned as `InProgress` while its time slot is running (it is not set by hand).
- Completing an appointment also records its payment (`PaymentDate`); it is allowed once the appointment has started.
- Appointments can be cancelled until they are completed. Only cancelled appointments, or scheduled ones that have not started, can be deleted.
- Users, clients and services that have appointments cannot be deleted; a service can be deactivated instead.

## Database

To start over with an empty database:

```powershell
dotnet ef database drop --force --project Infrastructure --startup-project BarberSoft
dotnet ef database update --project Infrastructure --startup-project BarberSoft
```

After changing an entity or the `DbContext`, add a new migration (never edit one that was already applied):

```powershell
dotnet ef migrations add <DescriptiveName> --project Infrastructure --startup-project BarberSoft
```

## Known limitations

- **Overlapping appointments under concurrency**: the overlap check and the insert are two separate steps. Two requests for the same barber and time slot sent at the same instant can both pass the check and both be saved. Unlikely for a single barbershop; the fix would be wrapping both steps in a database transaction.
- **Tokens stay valid until they expire**: the API validates a JWT by its signature and expiration date, without querying the database. If a user is deleted or changes their password, tokens already issued keep working until they expire (1 hour). This is the standard behavior of stateless JWT authentication.
