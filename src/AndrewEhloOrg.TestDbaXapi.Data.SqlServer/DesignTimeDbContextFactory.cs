using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AndrewEhloOrg.TestDbaXapi.Data.Repositories;

namespace AndrewEhloOrg.TestDbaXapi.Data.SqlServer;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TestDbaXapiDbContext>
{
    public TestDbaXapiDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TestDbaXapiDbContext>();
        var connectionString = args.Length != 0 ? args[0] : "Server=(local);User=virto;Password=virto;Database=VirtoCommerce3;";

        builder.UseSqlServer(
            connectionString,
            options => options.MigrationsAssembly(typeof(SqlServerDataAssemblyMarker).Assembly.GetName().Name));

        return new TestDbaXapiDbContext(builder.Options);
    }
}
