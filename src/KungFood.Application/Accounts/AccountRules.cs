using System.Net.Mail;

namespace KungFood.Application.Accounts;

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
