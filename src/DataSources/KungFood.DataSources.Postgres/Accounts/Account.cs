using Microsoft.AspNetCore.Identity;

namespace KungFood.Infrastructure.Accounts;

public class Account : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = "";
}
