namespace KungFood.Application.Accounts;

public interface IAccounts
{
    Task<bool> EmailInUseAsync(string email);

    Task<bool> CreateAsync(AccountDetails account);

    Task<AccountDetails?> FindAsync(Guid id);
}
