using Microsoft.EntityFrameworkCore;

namespace EvgeshaXT.Models;

public class ApplicationContext : DbContext
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Entry> Entries { get; set; } = null!;
    public ApplicationContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=server.db");
        optionsBuilder.LogTo(Console.WriteLine, LogLevel.Warning);
    }
}