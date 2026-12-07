using Microsoft.AspNetCore.Identity;

namespace KungFood.DataSources.Postgres.Accounts;

/// <summary>The account as ASP.NET Core Identity stores it.</summary>
public class AccountUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = "";
}
