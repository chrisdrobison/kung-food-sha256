using KungFood.Domain.Accounts;

namespace KungFood.Repositories;

/// <summary>Where accounts are kept.</summary>
public interface IAccountRepository
{
    /// <summary>Whether an account already uses this email, whatever its case.</summary>
    Task<bool> EmailInUseAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Keeps a new account. False, with nothing kept, when its email is already in use.</summary>
    Task<bool> CreateAsync(Account account, CancellationToken cancellationToken = default);

    /// <summary>The account with this id, or null when there is none.</summary>
    Task<Account?> FindAsync(Guid id, CancellationToken cancellationToken = default);
}
