using KungFood.Application.Accounts;
using KungFood.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace KungFood.Infrastructure.Accounts;

public static class AccountStore
{
    // The EF model reads these options when it is built, so design time must apply them too.
    public static void ConfigureIdentity(IdentityOptions options)
    {
        options.User.RequireUniqueEmail = true;
        options.User.AllowedUserNameCharacters = "";
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    }

    public static IdentityBuilder AddAccountStore(this IServiceCollection services)
    {
        services.AddScoped<IAccounts, IdentityAccounts>();
        services.ConfigureWolverine(options => options.CodeGeneration.AlwaysUseServiceLocationFor<IAccounts>());
        return services.AddIdentityCore<Account>(ConfigureIdentity).AddEntityFrameworkStores<KungFoodDbContext>();
    }
}
