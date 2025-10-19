using Microsoft.EntityFrameworkCore;
using OpenWeatherMapApi.Infrastructure.Data;
using OpenWeatherMapApi.Infrastructure.Services;
using OpenWeatherMapApi.Core.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Add Entity Framework with PostgreSQL
builder.Services.AddDbContext<WeatherDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services
builder.Services.AddHttpClient<IWeatherService, WeatherService>();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "OpenWeatherMap API",
        Version = "v1",
        Description = "API REST para gestión de ciudades y datos meteorológicos",
        Contact = new() { Name = "OpenWeatherMap API" }
    });
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "OpenWeatherMap API V1");
        c.RoutePrefix = string.Empty; // Swagger as default page
        c.DocumentTitle = "OpenWeatherMap API";
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        // Recrear la base de datos con la nueva estructura simplificada
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
        logger.LogInformation("Database recreated successfully with new Weather table");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database");
    }
}

app.Run();
