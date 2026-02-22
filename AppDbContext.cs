using Microsoft.EntityFrameworkCore;

namespace blog__dotnet_infinite_scroll;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Person> People { get; set; }
}