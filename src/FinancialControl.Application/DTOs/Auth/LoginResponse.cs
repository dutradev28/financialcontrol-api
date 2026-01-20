namespace FinancialControl.Application.DTOs.Auth;

public record LoginResponse(
    Guid UserId,
    string Name,
    string Email,
    string Token
);
