using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PruebaVentusUlisesGlz.Infrastructure.Data;

public class TaskDbContextFactory : IDesignTimeDbContextFactory<TaskDbContext>
{
    public TaskDbContext CreateDbContext(string[] args)
    {
        var connectionString = ReadDesignTimeConnectionString();
        var optionsBuilder = new DbContextOptionsBuilder<TaskDbContext>();
        optionsBuilder.UseSqlServer(connectionString);
        return new TaskDbContext(optionsBuilder.Options);
    }
    private static string ReadDesignTimeConnectionString()
    {
        var configuredConnectionString = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(configuredConnectionString))
            return configuredConnectionString;
        return "Server=.;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True";
    }
}
