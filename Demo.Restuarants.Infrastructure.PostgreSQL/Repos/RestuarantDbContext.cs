using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Demo.Restuarants.Infrastructure.PostgreSQL.Repos;

public class RestuarantDbContext
(
    DbContextOptions<RestuarantDbContext> options
) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
