using System.Security.Claims;
using KungFood.Application.Accounts;
using KungFood.Contracts;
using KungFood.Infrastructure.Accounts;
using Microsoft.AspNetCore.Identity;
using Wolverine;

namespace KungFood.Web.Auth;

internal static class AuthEndpoints
{
    public static WebApplication MapAuthApi(this WebApplication app)
    {
        var auth = app.MapGroup("/api/auth");

        auth.MapPost("/register/begin", BeginRegistration).AllowAnonymous();
        auth.MapPost("/register/finish", FinishRegistration).AllowAnonymous();
        auth.MapPost("/sign-in/begin", BeginSignIn).AllowAnonymous();
        auth.MapPost("/sign-in/finish", FinishSignIn).AllowAnonymous();
        auth.MapPost("/sign-out", SignOut);
        auth.MapGet("/me", Me);

        return app;
    }

    private static async Task<IResult> BeginRegistration(
        BeginRegistrationRequest request, IMessageBus bus, SignInManager<Account> signIn)
    {
        var started = await bus.InvokeAsync<RegistrationStarted>(
            new StartRegistration(request.Email ?? "", request.DisplayName ?? ""));
        if (started.Account is not { } account)
            return Refusal(started.Outcome);

        var options = await signIn.MakePasskeyCreationOptionsAsync(new PasskeyUserEntity
        {
            Id = account.Id.ToString(),
            Name = account.Email,
            DisplayName = account.DisplayName,
        });
        return Results.Content(options, "application/json");
    }

    private static async Task<IResult> FinishRegistration(
        HttpRequest request, IMessageBus bus, SignInManager<Account> signIn, UserManager<Account> users)
    {
        var credential = await ReadBody(request);
        var attestation = await Ceremony(() => signIn.PerformPasskeyAttestationAsync(credential));
        if (attestation is not { Succeeded: true } || !Guid.TryParse(attestation.UserEntity.Id, out var id))
            return PasskeyRejected();

        var outcome = await bus.InvokeAsync<RegistrationOutcome>(
            new CreateAccount(id, attestation.UserEntity.Name, attestation.UserEntity.DisplayName));
        if (outcome != RegistrationOutcome.Accepted)
            return Refusal(outcome);

        var account = await users.FindByIdAsync(id.ToString())
            ?? throw new InvalidOperationException("The account that was just created cannot be found.");
        if (!(await users.AddOrUpdatePasskeyAsync(account, attestation.Passkey)).Succeeded)
        {
            await users.DeleteAsync(account);
            return PasskeyRejected();
        }

        await signIn.SignInAsync(account, isPersistent: true);
        return Results.Ok(ToResponse(account));
    }

    private static async Task<IResult> BeginSignIn(SignInManager<Account> signIn) =>
        Results.Content(await signIn.MakePasskeyRequestOptionsAsync(null), "application/json");

    private static async Task<IResult> FinishSignIn(
        HttpRequest request, SignInManager<Account> signIn, UserManager<Account> users)
    {
        var credential = await ReadBody(request);
        var result = await Ceremony(() => signIn.PasskeySignInAsync(credential));
        if (result is not { Succeeded: true } || await users.GetUserAsync(request.HttpContext.User) is not { } account)
            return Results.Json(new ErrorResponse("sign_in_failed"), statusCode: StatusCodes.Status401Unauthorized);

        return Results.Ok(ToResponse(account));
    }

    private static async Task<IResult> SignOut(SignInManager<Account> signIn)
    {
        await signIn.SignOutAsync();
        return Results.NoContent();
    }

    private static async Task<IResult> Me(ClaimsPrincipal user, IMessageBus bus)
    {
        if (!Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            || await bus.InvokeAsync<AccountDetails?>(new GetAccount(id)) is not { } account)
            return Results.Unauthorized();

        return Results.Ok(new AccountResponse(account.Id, account.Email, account.DisplayName));
    }

    private static AccountResponse ToResponse(Account account) =>
        new(account.Id, account.Email!, account.DisplayName);

    // Identity throws when the ceremony's state cookie is absent; to the caller that is a refused credential.
    private static async Task<T?> Ceremony<T>(Func<Task<T>> perform) where T : class
    {
        try
        {
            return await perform();
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    private static async Task<string> ReadBody(HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        return await reader.ReadToEndAsync();
    }

    private static IResult PasskeyRejected() =>
        Results.Json(new ErrorResponse("passkey_rejected"), statusCode: StatusCodes.Status400BadRequest);

    private static IResult Refusal(RegistrationOutcome outcome) => outcome switch
    {
        RegistrationOutcome.EmailInvalid => Results.BadRequest(new ErrorResponse("email_invalid")),
        RegistrationOutcome.DisplayNameMissing => Results.BadRequest(new ErrorResponse("display_name_missing")),
        RegistrationOutcome.DisplayNameTooLong => Results.BadRequest(new ErrorResponse("display_name_too_long")),
        RegistrationOutcome.EmailTaken => Results.Conflict(new ErrorResponse("email_taken")),
        _ => throw new ArgumentOutOfRangeException(nameof(outcome)),
    };
}
