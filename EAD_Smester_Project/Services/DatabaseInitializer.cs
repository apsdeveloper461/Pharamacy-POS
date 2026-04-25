using EAD_Smester_Project.Data;

namespace EAD_Smester_Project.Services;

public static class DatabaseInitializer
{
    public static void Initialize(AppDbContextFactory dbContextFactory)
    {
        using var dbContext = dbContextFactory.CreateDbContext();
        dbContext.Database.EnsureDeleted();
        dbContext.Database.EnsureCreated();
    }
}
