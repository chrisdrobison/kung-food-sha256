namespace KungFood.Application.Accounts;

public static class StartRegistrationHandler
{
    public static async Task<RegistrationStarted> Handle(StartRegistration command, IAccounts accounts)
    {
        var email = AccountRules.CleanEmail(command.Email);
        var displayName = AccountRules.CleanDisplayName(command.DisplayName);

        var outcome = AccountRules.Check(email, displayName);
        if (outcome != RegistrationOutcome.Accepted)
            return new RegistrationStarted(outcome, null);

        if (await accounts.EmailInUseAsync(email))
            return new RegistrationStarted(RegistrationOutcome.EmailTaken, null);

        return new RegistrationStarted(outcome, new AccountDetails(Guid.CreateVersion7(), email, displayName));
    }
}
