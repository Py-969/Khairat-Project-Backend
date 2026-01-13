using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } 
    public DbSet<User> UsersTable { get; set; } = null!; 

    //public DbSet<Product> Products { get; set; } = null!;

}
