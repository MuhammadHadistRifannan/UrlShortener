using Microsoft.EntityFrameworkCore;

namespace backend;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> option) : base(options: option)
    {
        
    }

    public DbSet<urls> urls {get;set;}
}
