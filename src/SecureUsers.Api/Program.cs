using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecureUsers.Application.Interfaces;
using SecureUsers.Domain.Entities;
using SecureUsers.Infrastructure.Persistence;
using SecureUsers.Infrastructure.Security;
using SecureUsers.Infrastructure.Seed;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using SecureUsers.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ======================
//  DbContext (MySQL Aiven, configurable)
// ======================

// 1️⃣ Primero intenta leer de appsettings.json → "ConnectionStrings:DefaultConnection"
// 2️⃣ Si no está, busca en variable de entorno DEFAULT_CONNECTION
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? Environment.GetEnvironmentVariable("DEFAULT_CONNECTION")
                      ?? throw new InvalidOperationException(
                          "Connection string 'DefaultConnection' not found. " +
                          "Configúrala en appsettings.json o en la variable de entorno DEFAULT_CONNECTION.");

// 👉 Para MySQL (Pomelo)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    // Si quisieras SQLite en local, cambiarías esto por:
    // options.UseSqlite(connectionString);
});

// ======================
// Identity
// ======================
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequiredLength = 8;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager();

// ======================
// JWT Options + Generator
// ======================
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

// Servicios de aplicación
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();

// ======================
// Autenticación JWT
// ======================
var jwtSection = builder.Configuration.GetSection("Jwt");

// La clave puede venir del appsettings o de variable de entorno (recomendado en despliegue)
var jwtKey = jwtSection["Key"]
             ?? Environment.GetEnvironmentVariable("JWT__KEY")
             ?? throw new InvalidOperationException(
                 "JWT Key no configurada. Define 'Jwt:Key' en appsettings o 'JWT__KEY' como variable de entorno.");

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ======================
// Swagger
// ======================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // si luego quieres, aquí puedes agregar configuración para JWT en Swagger

var app = builder.Build();

// ======================
// Migraciones / Seed
// ======================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();

    // 👉 Con MySQL es mucho mejor usar Migrate() que EnsureCreated()
    await db.Database.MigrateAsync();

    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    await IdentitySeeder.SeedAsync(userManager, roleManager);
}

// ======================
// Middleware
// ======================

// Swagger siempre habilitado (útil mientras desarrollas y pruebas)
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
