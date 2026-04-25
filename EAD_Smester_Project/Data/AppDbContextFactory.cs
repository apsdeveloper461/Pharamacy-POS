using Microsoft.EntityFrameworkCore;

namespace EAD_Smester_Project.Data;

public sealed class AppDbContextFactory
{
    public AppDbContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(DbConfiguration.ConnectionString);

        return new AppDbContext(optionsBuilder.Options);
    }
}
