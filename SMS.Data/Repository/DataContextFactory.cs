using Microsoft.EntityFrameworkCore;
using SMS.Data.Repository;

namespace SMS.Data.Repository;
public static class DataContextFactory
{
    public static DataContext CreateTestContext()  {
        
        var options = new DbContextOptionsBuilder<DataContext>()            
            .UseSqlite("DataSource=:memory:")
            .Options;
        
        var context = new DataContext(options);
        context.Database.OpenConnection(); // Required for in-memory SQLite
        context.Initialise();
        return context;
    }
}