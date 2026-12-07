namespace KungFood.Application.Accounts;

public static class GetAccountHandler
{
    public static Task<AccountDetails?> Handle(GetAccount query, IAccounts accounts) => accounts.FindAsync(query.Id);
}
