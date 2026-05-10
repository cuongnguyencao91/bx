using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BlueTech.Infrastructure.Persistence;

/// <summary>Design-time factory cho: dotnet ef migrations add ... -p Infrastructure -s Api</summary>
public sealed class BlueTechDbContextFactory : IDesignTimeDbContextFactory<BlueTechDbContext>
{
    public BlueTechDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BlueTechDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=BlueTechDb;Trusted_Connection=True;MultipleActiveResultSets=true");
        return new BlueTechDbContext(optionsBuilder.Options);
    }
}
