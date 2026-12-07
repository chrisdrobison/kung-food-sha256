namespace KungFood.Contracts;

public record BeginRegistrationRequest(string? Email, string? DisplayName);

public record AccountResponse(Guid Id, string Email, string DisplayName);

public record ErrorResponse(string Error);
