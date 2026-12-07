using KungFood.Infrastructure.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;

namespace KungFood.Infrastructure.Persistence;

// Lets `dotnet ef` build the context without the AppHost. Migration scaffolding never connects.
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<KungFoodDbContext>
{
    public KungFoodDbContext CreateDbContext(string[] args)
    {
        var services = new ServiceCollection();
        services.AddOptions<IdentityOptions>().Configure(AccountStore.ConfigureIdentity);

        var options = new DbContextOptionsBuilder<KungFoodDbContext>()
            .UseNpgsql("Host=localhost;Database=kungfood")
            .UseApplicationServiceProvider(services.BuildServiceProvider())
            .Options;

        return new KungFoodDbContext(options);
    }
}
