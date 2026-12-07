using KungFood.Application.Accounts;
using Microsoft.Extensions.DependencyInjection;

namespace KungFood.Specs.Accounts;

public class RegisteringAnAccount
{
    [Test]
    public async Task Starting_a_registration_with_a_new_email_is_accepted_and_names_the_account_to_create()
    {
        await using var system = await StartAsync();

        var started = await system.Send<RegistrationStarted>(new StartRegistration("Sam@Example.com ", " Sam Cook "));

        await Assert.That(started.Outcome).IsEqualTo(RegistrationOutcome.Accepted);
        await Assert.That(started.Account!.Email).IsEqualTo("sam@example.com");
        await Assert.That(started.Account.DisplayName).IsEqualTo("Sam Cook");
        await Assert.That(started.Account.Id).IsNotEqualTo(Guid.Empty);
        await Assert.That(system.Fake<InMemoryAccounts>().All).IsEmpty();
    }

    [Test]
    [Arguments("")]
    [Arguments("   ")]
    [Arguments("not-an-email")]
    [Arguments("two@@example.com")]
    [Arguments("sam@")]
    [Arguments("Sam <sam@example.com>")]
    public async Task Starting_a_registration_with_an_unusable_email_is_refused(string email)
    {
        await using var system = await StartAsync();

        var started = await system.Send<RegistrationStarted>(new StartRegistration(email, "Sam"));

        await Assert.That(started.Outcome).IsEqualTo(RegistrationOutcome.EmailInvalid);
        await Assert.That(started.Account).IsNull();
    }

    [Test]
    public async Task Starting_a_registration_without_a_display_name_is_refused()
    {
        await using var system = await StartAsync();

        var started = await system.Send<RegistrationStarted>(new StartRegistration("sam@example.com", "   "));

        await Assert.That(started.Outcome).IsEqualTo(RegistrationOutcome.DisplayNameMissing);
    }

    [Test]
    public async Task Starting_a_registration_with_a_display_name_over_one_hundred_characters_is_refused()
    {
        await using var system = await StartAsync();

        var started = await system.Send<RegistrationStarted>(new StartRegistration("sam@example.com", new string('a', 101)));

        await Assert.That(started.Outcome).IsEqualTo(RegistrationOutcome.DisplayNameTooLong);
    }

    [Test]
    public async Task Starting_a_registration_with_an_email_already_in_use_is_refused_whatever_its_case()
    {
        await using var system = await StartAsync();
        await system.Send<RegistrationOutcome>(new CreateAccount(Guid.NewGuid(), "sam@example.com", "Sam"));

        var started = await system.Send<RegistrationStarted>(new StartRegistration("SAM@example.com", "Another Sam"));

        await Assert.That(started.Outcome).IsEqualTo(RegistrationOutcome.EmailTaken);
    }

    [Test]
    public async Task Creating_an_account_stores_it_with_the_cleaned_up_email_and_name()
    {
        await using var system = await StartAsync();
        var id = Guid.NewGuid();

        var outcome = await system.Send<RegistrationOutcome>(new CreateAccount(id, " Sam@Example.com", " Sam "));

        await Assert.That(outcome).IsEqualTo(RegistrationOutcome.Accepted);
        await Assert.That(system.Fake<InMemoryAccounts>().All).IsEquivalentTo([new AccountDetails(id, "sam@example.com", "Sam")]);
    }

    [Test]
    public async Task Creating_a_second_account_with_the_same_email_is_refused_and_keeps_the_first()
    {
        await using var system = await StartAsync();
        var first = Guid.NewGuid();
        await system.Send<RegistrationOutcome>(new CreateAccount(first, "sam@example.com", "Sam"));

        var outcome = await system.Send<RegistrationOutcome>(new CreateAccount(Guid.NewGuid(), "Sam@example.com", "Other"));

        await Assert.That(outcome).IsEqualTo(RegistrationOutcome.EmailTaken);
        await Assert.That(system.Fake<InMemoryAccounts>().All.Select(a => a.Id)).IsEquivalentTo([first]);
    }

    [Test]
    public async Task Creating_an_account_with_a_blank_display_name_is_refused()
    {
        await using var system = await StartAsync();

        var outcome = await system.Send<RegistrationOutcome>(new CreateAccount(Guid.NewGuid(), "sam@example.com", ""));

        await Assert.That(outcome).IsEqualTo(RegistrationOutcome.DisplayNameMissing);
        await Assert.That(system.Fake<InMemoryAccounts>().All).IsEmpty();
    }

    [Test]
    public async Task Looking_up_an_account_returns_its_details_and_nothing_for_an_unknown_id()
    {
        await using var system = await StartAsync();
        var id = Guid.NewGuid();
        await system.Send<RegistrationOutcome>(new CreateAccount(id, "sam@example.com", "Sam"));

        var found = await system.Send<AccountDetails?>(new GetAccount(id));
        var missing = await system.Send<AccountDetails?>(new GetAccount(Guid.NewGuid()));

        await Assert.That(found).IsEqualTo(new AccountDetails(id, "sam@example.com", "Sam"));
        await Assert.That(missing).IsNull();
    }

    private static Task<SpecSystem> StartAsync() =>
        SpecSystem.StartAsync(services =>
        {
            services.AddSingleton<InMemoryAccounts>();
            services.AddSingleton<IAccounts>(sp => sp.GetRequiredService<InMemoryAccounts>());
        });
}
