using Microsoft.EntityFrameworkCore;
using WebbOffice.API.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Services ────────────────────────────────────────────────────────────────

// MySQL via Pomelo EF Core provider
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<WebbOfficeDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 30)), // Safe standard version to prevent startup crash when MySQL is offline
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null
        )
    )
);

// CORS — allow the static frontend (file:// or any local dev server)
builder.Services.AddCors(options =>
{
    options.AddPolicy("WebbOfficeFrontend", policy =>
        policy
            .AllowAnyOrigin()   // tighten this in production
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});

builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Webb Office API",
        Version     = "v1",
        Description = "Backend API for the Webb Office browser-based document editor."
    });
});

// ── Pipeline ─────────────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Webb Office API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("WebbOfficeFrontend");
app.UseAuthorization();
app.MapControllers();

// Auto-apply pending migrations on startup (dev convenience)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<WebbOfficeDbContext>();
    try
    {
        dbContext.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var log = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        log.LogError(ex, "Database initialization failed. Ensure MySQL is running and connection string is correct.");
    }
}

app.Run();
