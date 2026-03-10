using System.Reflection;
using Microsoft.EntityFrameworkCore;
using VirtoCommerce.Platform.Data.Infrastructure;

namespace AndrewEhloOrg.TestDbaXapi.Data.Repositories;

public class TestDbaXapiDbContext : DbContextBase
{
    public TestDbaXapiDbContext(DbContextOptions<TestDbaXapiDbContext> options)
        : base(options)
    {
    }

    protected TestDbaXapiDbContext(DbContextOptions options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //modelBuilder.Entity<TestDbaXapiEntity>().ToTable("TestDbaXapi").HasKey(x => x.Id);
        //modelBuilder.Entity<TestDbaXapiEntity>().Property(x => x.Id).HasMaxLength(IdLength).ValueGeneratedOnAdd();

        switch (Database.ProviderName)
        {
            case "Pomelo.EntityFrameworkCore.MySql":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestDbaXapi.Data.MySql"));
                break;
            case "Npgsql.EntityFrameworkCore.PostgreSQL":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestDbaXapi.Data.PostgreSql"));
                break;
            case "Microsoft.EntityFrameworkCore.SqlServer":
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.Load("AndrewEhloOrg.TestDbaXapi.Data.SqlServer"));
                break;
        }
    }
}
