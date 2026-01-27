using Microsoft.EntityFrameworkCore;

namespace ContactManager.Db;

public class DataContext : DbContext
{
    public DbSet<EntityContact> Contacts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=contacts.db");
    }
}
