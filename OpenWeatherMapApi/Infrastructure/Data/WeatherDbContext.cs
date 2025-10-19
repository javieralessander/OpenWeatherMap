using Microsoft.EntityFrameworkCore;
using OpenWeatherMapApi.Core.Entities;

namespace OpenWeatherMapApi.Infrastructure.Data
{
    public class WeatherDbContext : DbContext
    {
        public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options) { }

        // DbSet para la entidad Weather
        public DbSet<Weather> Weathers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad Weather
            modelBuilder.Entity<Weather>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CityName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Country).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Temperature).HasColumnType("decimal(5,2)");
                entity.Property(e => e.FeelsLike).HasColumnType("decimal(5,2)");
                entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Humidity).IsRequired();
                entity.Property(e => e.WindSpeed).HasColumnType("decimal(6,2)");
                entity.Property(e => e.Icon).HasMaxLength(10);
                entity.Property(e => e.Date).HasMaxLength(50);
                entity.Property(e => e.ConsultedAt).IsRequired();

                // Índice para mejorar rendimiento en consultas por ciudad y fecha
                entity.HasIndex(e => new { e.CityName, e.ConsultedAt });
            });
        }
    }
}