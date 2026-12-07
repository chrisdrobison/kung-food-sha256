using KungFood.Application.Accounts;

namespace KungFood.Specs.Accounts;

public sealed class InMemoryAccounts : IAccounts
{
    private readonly List<AccountDetails> _accounts = [];

    public IReadOnlyList<AccountDetails> All => _accounts;

    public Task<bool> EmailInUseAsync(string email) =>
        Task.FromResult(_accounts.Any(a => a.Email == email));

    public Task<bool> CreateAsync(AccountDetails account)
    {
        if (_accounts.Any(a => a.Email == account.Email))
            return Task.FromResult(false);

        _accounts.Add(account);
        return Task.FromResult(true);
    }

    public Task<AccountDetails?> FindAsync(Guid id) =>
        Task.FromResult(_accounts.FirstOrDefault(a => a.Id == id));
}
