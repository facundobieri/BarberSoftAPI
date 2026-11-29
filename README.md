# BarberSoft API

## Requirements

- .NET 10 SDK
- PowerShell 7.4 or later

From the repository root, restore the solution and install the EF Core CLI once per machine.

```powershell
dotnet restore BarberSoft.slnx
dotnet tool install --global dotnet-ef --version 10.0.11
```

## Local configuration

Generate a JWT signing key for your machine and store it in .NET User Secrets.

```powershell
@{ 'Jwt:Key' = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)) } |
    ConvertTo-Json -Compress |
    dotnet user-secrets set --project BarberSoft | Out-Null
```

Use the same absolute SQLite path for EF Core, the initialization command, and the API. Run these commands from the repository root in the same PowerShell session.

```powershell
$dbPath = Join-Path $PWD.Path 'BarberSoft/barbersoftdb.local.db'
$env:ConnectionStrings__DefaultConnection = "Data Source=$dbPath"
dotnet ef database update --project Infrastructure --startup-project BarberSoft --connection $env:ConnectionStrings__DefaultConnection
dotnet run --project BarberSoft --no-launch-profile -- init-sysadmin
```

Enter the name, email, and password for your first SysAdmin when prompted. The password input is hidden and must be at least eight characters long.

## Run and sign in

```powershell
dotnet dev-certs https --trust
dotnet run --project BarberSoft --launch-profile https
```

OpenAPI is available at [https://localhost:7284/openapi/v1.json](https://localhost:7284/openapi/v1.json).

With the API running, use a second PowerShell terminal to sign in and request your profile.

```powershell
$account = Get-Credential -Message 'Enter your SysAdmin email and password'
$body = @{
    email = $account.UserName
    password = $account.GetNetworkCredential().Password
} | ConvertTo-Json -Compress
$session = Invoke-RestMethod -Method Post -Uri 'https://localhost:7284/api/auth/login' -ContentType 'application/json' -Body $body
Invoke-RestMethod -Uri 'https://localhost:7284/api/auth/me' -Headers @{ Authorization = "Bearer $($session.token)" }
```

The profile response should contain your email and the `SysAdmin` role.
