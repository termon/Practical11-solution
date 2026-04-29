using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using SMS.Data.Entities;

namespace SMS.Data.Repository;

// internal accessibility means context is only accessible inside SMS.Data project
public class DataContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    public DbSet<Ticket> Tickets { get; set; }

    public DbSet<User> Users { get; set; }
   
    
     public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    // custom method used in development to keep database in sync with models
    public void Initialise() 
    {
        Database.EnsureDeleted();
        Database.EnsureCreated();
    }
    
}
 
