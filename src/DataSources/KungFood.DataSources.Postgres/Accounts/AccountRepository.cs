using KungFood.Domain.Accounts;
using KungFood.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace KungFood.DataSources.Postgres.Accounts;

internal sealed class AccountRepository(UserManager<AccountUser> users) : IAccountRepository
{
    public async Task<bool> EmailInUseAsync(string email, CancellationToken cancellationToken = default) =>
        await users.FindByEmailAsync(email) is not null;

    public async Task<bool> CreateAsync(Account account, CancellationToken cancellationToken = default)
    {
        IdentityResult result;
        try
        {
            result = await users.CreateAsync(new AccountUser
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

    public async Task<Account?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await users.FindByIdAsync(id.ToString());
        return user is null ? null : new Account(user.Id, user.Email!, user.DisplayName);
    }
}
