namespace FinancialControl.Application.DTOs.Users;

public record UserResponse(
    Guid Id,
    string Name,
    string Email,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
