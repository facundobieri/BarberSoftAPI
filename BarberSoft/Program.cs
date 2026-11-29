using Application.Interfaces;
using Application.Services;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using BarberSoft.Security;

var initializeSysAdmin = args is ["init-sysadmin"];
var builder = WebApplication.CreateBuilder(initializeSysAdmin ? [] : args);

#region HTTP Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Use Nager.Date as the source for Argentine public holidays.
builder.Services.AddHttpClient("Holidays", client =>
{
    client.BaseAddress = new Uri("https://nagerholidays.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

#endregion

#region Database Configuration

builder.Services.AddDbContext<BarberSoftDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

#region Dependency Injection
// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();


// Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<JwtTokenService>();

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
#endregion

#region JWT Configuration

builder.Services.AddOptions<JwtSettings>()
    .BindConfiguration("Jwt")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Issuer), "Jwt:Issuer is required.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience), "Jwt:Audience is required.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Key), "Jwt:Key is required.")
    .Validate(settings =>
    {
        if (string.IsNullOrWhiteSpace(settings.Key))
            return true;

        var keyBytes = new byte[settings.Key.Length];
        return Convert.TryFromBase64String(settings.Key, keyBytes, out var bytesWritten) && bytesWritten >= 32;
    }, "Jwt:Key must be valid Base64 and decode to at least 32 bytes.")
    .Validate(settings => settings.ExpirationMinutes > 0, "Jwt:ExpirationMinutes must be greater than zero.")
    .ValidateOnStart();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
    {
        var settings = jwtOptions.Value;

        var keyBytes = Convert.FromBase64String(settings.Key);

        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = settings.Issuer,

            ValidateAudience = true,
            ValidAudience = settings.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();

#endregion

var app = builder.Build();

if (initializeSysAdmin)
{
    await using (app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        Environment.ExitCode = await SysAdminInitializer.RunAsync(
            scope.ServiceProvider.GetRequiredService<BarberSoftDbContext>(),
            scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>());
    }

    return;
}

#region Middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();
