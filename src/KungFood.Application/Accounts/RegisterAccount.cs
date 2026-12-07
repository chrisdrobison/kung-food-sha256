using System.Net.Mail;

namespace KungFood.Application.Accounts;

public record StartRegistration(string Email, string DisplayName);

public record CreateAccount(Guid Id, string Email, string DisplayName);

public record GetAccount(Guid Id);

public enum RegistrationOutcome
{
    Accepted,
    EmailInvalid,
    EmailTaken,
    DisplayNameMissing,
    DisplayNameTooLong,
}

public record RegistrationStarted(RegistrationOutcome Outcome, AccountDetails? Account);

public static class AccountRules
{
    public const int DisplayNameMaxLength = 100;

    public static RegistrationOutcome Check(string email, string displayName)
    {
        if (!IsEmail(email))
            return RegistrationOutcome.EmailInvalid;
        if (displayName.Length == 0)
            return RegistrationOutcome.DisplayNameMissing;
        if (displayName.Length > DisplayNameMaxLength)
            return RegistrationOutcome.DisplayNameTooLong;
        return RegistrationOutcome.Accepted;
    }

    public static string CleanEmail(string? email) => (email ?? "").Trim().ToLowerInvariant();

    public static string CleanDisplayName(string? displayName) => (displayName ?? "").Trim();

    private static bool IsEmail(string email) =>
        email.Length is > 0 and <= 254
        && MailAddress.TryCreate(email, out var parsed)
        && parsed.Address == email
        && parsed.Host.Contains('.');
}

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

public static class GetAccountHandler
{
    public static Task<AccountDetails?> Handle(GetAccount query, IAccounts accounts) => accounts.FindAsync(query.Id);
}
