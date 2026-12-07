namespace KungFood.Application.Accounts;

/// <summary>Creates the account a registration named, once its passkey has been verified.</summary>
public sealed record CreateAccount(Guid Id, string Email, string DisplayName);
