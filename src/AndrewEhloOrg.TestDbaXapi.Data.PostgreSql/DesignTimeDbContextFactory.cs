using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestDbaXapi.Data.Repositories;

namespace AndrewEhloOrg.TestDbaXapi.Data.PostgreSql;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestDbaXapiDbContext>
{
    public TestDbaXapiDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestDbaXapiDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=localhost;Username=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseNpgsql(
            connectionString,
            options => options.MigrationsAssembly(typeof(PostgreSqlDataAssemblyMarker).Assembly.GetName().Name));

        return new TestDbaXapiDbContext(builder.Options);
    }
}
