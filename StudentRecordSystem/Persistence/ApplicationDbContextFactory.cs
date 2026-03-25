using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudentRecordSystem.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "StudentRecords.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
