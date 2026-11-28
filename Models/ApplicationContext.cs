using Microsoft.EntityFrameworkCore;

namespace EvgeshaXT.Models;

public class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
}