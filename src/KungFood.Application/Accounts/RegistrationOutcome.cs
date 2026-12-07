namespace KungFood.Application.Accounts;

public enum RegistrationOutcome
{
    Accepted,
    EmailInvalid,
    EmailTaken,
    DisplayNameMissing,
    DisplayNameTooLong,
}
