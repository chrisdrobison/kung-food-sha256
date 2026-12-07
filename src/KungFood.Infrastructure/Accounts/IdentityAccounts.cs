using KungFood.Application.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace KungFood.Infrastructure.Accounts;

public sealed class IdentityAccounts(UserManager<Account> users) : IAccounts
{
    public async Task<bool> EmailInUseAsync(string email) => await users.FindByEmailAsync(email) is not null;

    public async Task<bool> CreateAsync(AccountDetails account)
    {
        IdentityResult result;
        try
        {
            result = await users.CreateAsync(new Account
            {
                Id = account.Id,
                UserName = account.Email,
                Email = account.Email,
                DisplayName = account.DisplayName,
            });
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return false;
        }

        if (result.Succeeded)
            return true;
        if (result.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
            return false;

        throw new InvalidOperationException(
            "The account could not be created: " + string.Join("; ", result.Errors.Select(e => e.Code)));
    }

    public async Task<AccountDetails?> FindAsync(Guid id)
    {
        var account = await users.FindByIdAsync(id.ToString());
        return account is null ? null : new AccountDetails(account.Id, account.Email!, account.DisplayName);
    }
}
