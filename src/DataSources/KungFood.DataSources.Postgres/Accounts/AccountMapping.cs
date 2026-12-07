using KungFood.Domain.Accounts;

namespace KungFood.DataSources.Postgres.Accounts;

internal static class AccountMapping
{
    public static Account ToDomain(this AccountRow row) => new(row.Id, row.Email, row.DisplayName);

    public static Passkey ToDomain(this PasskeyRow row) => new(
        row.CredentialId,
        row.PublicKey,
        checked((uint)row.SignCount),
        row.CreatedAt,
        row.Transports,
        row.IsUserVerified,
        row.IsBackupEligible,
        row.IsBackedUp,
        row.AttestationObject,
        row.ClientDataJson,
        row.Aaguid,
        row.Name);

    public static PasskeyRow ToRow(this Passkey passkey, Guid accountId) => new()
    {
        CredentialId = passkey.CredentialId,
        AccountId = accountId,
        PublicKey = passkey.PublicKey,
        SignCount = passkey.SignCount,
        CreatedAt = passkey.CreatedAt,
        Transports = [.. passkey.Transports],
        IsUserVerified = passkey.IsUserVerified,
        IsBackupEligible = passkey.IsBackupEligible,
        IsBackedUp = passkey.IsBackedUp,
        AttestationObject = passkey.AttestationObject,
        ClientDataJson = passkey.ClientDataJson,
        Aaguid = passkey.Aaguid,
        Name = passkey.Name,
    };
}
