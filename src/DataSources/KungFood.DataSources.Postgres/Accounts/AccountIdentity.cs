using Microsoft.AspNetCore.Identity;

namespace KungFood.DataSources.Postgres.Accounts;

internal static class AccountIdentity
{
    // The EF model reads these options when it is built, so design time must apply them too.
    public static void Configure(IdentityOptions options)
    {
        options.User.RequireUniqueEmail = true;
        options.User.AllowedUserNameCharacters = "";
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    }
}
