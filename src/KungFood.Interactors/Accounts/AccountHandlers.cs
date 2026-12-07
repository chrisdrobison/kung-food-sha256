using FluentResults;
using KungFood.Application.Accounts;
using KungFood.Domain.Accounts;
using KungFood.Repositories;
using Wolverine.Attributes;

namespace KungFood.Interactors.Accounts;

[WolverineHandler]
public static class AccountHandlers
{
    public static async Task<Result<Account>> Handle(
        StartRegistration command, IAccountRepository accounts, CancellationToken cancellationToken)
    {
        var email = AccountRules.CleanEmail(command.Email);
        var displayName = AccountRules.CleanDisplayName(command.DisplayName);

        if (Refusal(email, displayName) is { } refusal)
            return Result.Fail<Account>(refusal);

        if (await accounts.EmailInUseAsync(email, cancellationToken))
            return Result.Fail<Account>(new EmailTaken());

        return Result.Ok(new Account(Guid.CreateVersion7(), email, displayName));
    }

    public static async Task<Result> Handle(
        CreateAccount command, IAccountRepository accounts, CancellationToken cancellationToken)
    {
        var email = AccountRules.CleanEmail(command.Email);
        var displayName = AccountRules.CleanDisplayName(command.DisplayName);

        if (Refusal(email, displayName) is { } refusal)
            return Result.Fail(refusal);

        return await accounts.CreateAsync(new Account(command.Id, email, displayName), cancellationToken)
            ? Result.Ok()
            : Result.Fail(new EmailTaken());
    }

    public static async Task<Result<Account>> Handle(
        GetAccount query, IAccountRepository accounts, CancellationToken cancellationToken) =>
        await accounts.FindAsync(query.Id, cancellationToken) is { } account
            ? Result.Ok(account)
            : Result.Fail<Account>(new NoSuchAccount());

    private static Error? Refusal(string email, string displayName)
    {
        if (!AccountRules.IsEmail(email))
            return new EmailInvalid();
        if (displayName.Length == 0)
            return new DisplayNameMissing();
        if (displayName.Length > AccountRules.DisplayNameMaxLength)
            return new DisplayNameTooLong(AccountRules.DisplayNameMaxLength);
        return null;
    }
}
