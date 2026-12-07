using KungFood.Domain.Accounts;
using KungFood.Repositories;

namespace KungFood.Specs.Accounts;

public sealed class InMemoryAccountRepository : IAccountRepository
{
    private readonly List<Account> _accounts = [];

    public IReadOnlyList<Account> All => _accounts;

    public Task<bool> EmailInUseAsync(string email, CancellationToken cancellationToken = default) =>
        Task.FromResult(_accounts.Any(a => a.Email == email));

    public Task<bool> CreateAsync(Account account, CancellationToken cancellationToken = default)
    {
        if (_accounts.Any(a => a.Email == account.Email))
            return Task.FromResult(false);

        _accounts.Add(account);
        return Task.FromResult(true);
    }

    public Task<Account?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_accounts.FirstOrDefault(a => a.Id == id));
}
