namespace KungFood.DataSources.Postgres.Accounts;

public sealed class AccountRow
{
    public Guid Id { get; set; }

    public string Email { get; set; } = "";

    public string DisplayName { get; set; } = "";

    public List<PasskeyRow> Passkeys { get; set; } = [];
}
