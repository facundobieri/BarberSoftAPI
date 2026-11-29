using Application.Interfaces;
using Application.Services;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using BarberSoft.Middleware;
using BarberSoft.Security;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

#region HTTP Services
builder.Services.AddControllers()
    // Los enums (estado del turno, rol) viajan como texto en el JSON: "Scheduled", "Barber".
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
    {
        // Los errores de validación automática ([Required], [Range], JSON inválido...)
        // usan la misma forma { "message": "..." } que el resto de los errores.
        options.InvalidModelStateResponseFactory = context =>
        {
            // JSON mal formado o un valor del tipo equivocado (ej. "status": "Volando"): mensaje legible.
            var jsonError = context.ModelState.Keys.FirstOrDefault(key =>
                key.StartsWith('$') && context.ModelState[key]!.Errors.Count > 0);

            if (jsonError != null)
            {
                var field = jsonError.TrimStart('$', '.');
                return new BadRequestObjectResult(new
                {
                    message = field == "" ? "The request body is not valid JSON." : $"Invalid value for '{field}'."
                });
            }

            var errors = context.ModelState.Values
                .SelectMany(entry => entry.Errors)
                .Select(error => error.ErrorMessage)
                .Where(errorMessage => !string.IsNullOrWhiteSpace(errorMessage))
                .Distinct();

            var message = string.Join(" ", errors);

            return new BadRequestObjectResult(new
            {
                message = string.IsNullOrWhiteSpace(message) ? "The request is invalid." : message
            });
        };
    });
builder.Services.AddOpenApi();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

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
builder.Services.AddScoped<ITokenService, JwtTokenService>();

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
#endregion

#region JWT Configuration

// La clave secreta va en User Secrets (nunca en appsettings.json ni en el repo).
var secretForKey = builder.Configuration["Authentication:SecretForKey"] ?? string.Empty;

// Qué tiene que verificar .NET en el JWT de cada request y contra qué valores.
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Authentication:Issuer"],
            ValidAudience = builder.Configuration["Authentication:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretForKey))
        };
    });

builder.Services.AddAuthorization();

#endregion

var app = builder.Build();

// Sin la clave la API no puede firmar ni validar tokens, así que no arranca.
// Va después de Build() para que las herramientas de EF (migraciones) funcionen aunque falte la clave.
if (secretForKey.Length < 32)
    throw new InvalidOperationException(
        "Missing 'Authentication:SecretForKey' in User Secrets (at least 32 characters). See README.");

#region Middleware
// Primero en el pipeline, para atrapar las excepciones de todo lo que viene después (usa GlobalExceptionHandler).
app.UseExceptionHandler(_ => { });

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
