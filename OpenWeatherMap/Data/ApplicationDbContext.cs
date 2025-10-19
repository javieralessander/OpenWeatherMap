using Microsoft.EntityFrameworkCore;

namespace OpenWeatherMapWebService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }


    }
}
