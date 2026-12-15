using DoseDay.Data;
using DoseDay.Models;
using DoseDay.Repositories;
using DoseDay.Repositories.Interfaces;
using DoseDay.Services;
using DoseDay.Services.Interfaces;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DoseDay")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'DoseDay'.");

builder.Services.AddDbContext<DoseDayDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDataProtection();

builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<DoseDayDbContext>()
    .AddDefaultTokenProviders();

var jwtSection = builder.Configuration.GetSection("Jwt");

var jwtKey = jwtSection["Key"]
    ?? throw new InvalidOperationException(
        "No se encontró la clave JWT. Configúrala en User Secrets.");

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,

            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<ITrackedItemRepository, TrackedItemRepository>();
builder.Services.AddScoped<IUsageScheduleRepository, UsageScheduleRepository>();
builder.Services.AddScoped<IConsumptionOccurrenceRepository, ConsumptionOccurrenceRepository>();
builder.Services.AddScoped<IInventoryMovementRepository, InventoryMovementRepository>();
builder.Services.AddHostedService<OccurrenceMaintenanceBackgroundService>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITrackedItemService, TrackedItemService>();
builder.Services.AddScoped<IUsageScheduleService, UsageScheduleService>();
builder.Services.AddScoped<IConsumptionOccurrenceService, ConsumptionOccurrenceService>();
builder.Services.AddScoped<IInventoryMovementService, InventoryMovementService>();
builder.Services.AddScoped<IOccurrenceMaintenanceService,OccurrenceMaintenanceService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("DoseDayFrontEnd", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("DoseDayFrontEnd");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();