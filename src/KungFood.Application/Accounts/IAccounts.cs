namespace KungFood.Application.Accounts;

public record AccountDetails(Guid Id, string Email, string DisplayName);

public interface IAccounts
{
    Task<bool> EmailInUseAsync(string email);

    Task<bool> CreateAsync(AccountDetails account);

    Task<AccountDetails?> FindAsync(Guid id);
}
