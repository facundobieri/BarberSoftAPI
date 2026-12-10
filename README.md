# BarberSoft API

REST API to manage a barbershop (users, clients, services and appointments), built with ASP.NET Core (.NET 10), Entity Framework Core + SQLite and JWT authentication.
It is consumed by a React front end ([BarberSoft-Front](https://github.com/rodrimadrid21/BarberSoft-Front)).

## Requirements

- .NET 10 SDK
- EF Core CLI (once per machine):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.11
```

## Setup

1. Store the JWT secret key in User Secrets (any text of at least 32 characters). It is never stored in `appsettings.json` or in the repository, and the API does not start without it.

```powershell
dotnet user-secrets set "Authentication:SecretForKey" "write-here-a-long-secret-of-at-least-32-characters" --project BarberSoft
```

2. Create the SQLite database by applying the migrations.

```powershell
dotnet ef database update --project Infrastructure --startup-project BarberSoft
```

## Initial SysAdmin

The migrations create one SysAdmin account (its password is stored hashed):

| Email | Password |
|---|---|
| `sysadmin@barbersoft.com` | `Sysadmin2026!` |

Change the password after the first sign-in with `PUT api/auth/me/password`.

## Run

```powershell
dotnet run --project BarberSoft --launch-profile https
```

The API listens on `https://localhost:7284` (OpenAPI at `/openapi/v1.json`) and accepts requests from the front end at `http://localhost:5173`.
If the browser rejects the certificate, run `dotnet dev-certs https --trust` once.

To try the endpoints, use `BarberSoft/BarberSoft.http`: run the login request first and paste the returned token into `@token`.

## Known limitations

- **Overlapping appointments under concurrency**: the overlap check and the insert are two separate steps, so two requests for the same barber and time slot sent at the same instant could both be saved. The fix would be wrapping both steps in a database transaction.
- **Tokens stay valid until they expire (1 hour)**: the API validates a JWT by its signature and expiration date, without querying the database, so deleting a user or changing their password does not invalidate tokens already issued. This is the standard behavior of stateless JWT authentication.
