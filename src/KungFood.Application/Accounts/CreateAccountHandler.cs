namespace KungFood.Application.Accounts;

public static class CreateAccountHandler
{
    public static async Task<RegistrationOutcome> Handle(CreateAccount command, IAccounts accounts)
    {
        var email = AccountRules.CleanEmail(command.Email);
        var displayName = AccountRules.CleanDisplayName(command.DisplayName);

        var outcome = AccountRules.Check(email, displayName);
        if (outcome != RegistrationOutcome.Accepted)
            return outcome;

        return await accounts.CreateAsync(new AccountDetails(command.Id, email, displayName))
            ? RegistrationOutcome.Accepted
            : RegistrationOutcome.EmailTaken;
    }
}
