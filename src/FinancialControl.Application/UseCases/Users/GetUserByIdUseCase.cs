using FinancialControl.Application.Common;
using FinancialControl.Application.DTOs.Users;
using FinancialControl.Domain.Interfaces;

namespace FinancialControl.Application.UseCases.Users;

public class GetUserByIdUseCase
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserResponse>> ExecuteAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
            return Result<UserResponse>.Failure("User not found.");

        var response = new UserResponse(
            user.Id,
            user.Name,
            user.Email.Value,
            user.IsActive,
            user.CreatedAt,
            user.UpdatedAt
        );

        return Result<UserResponse>.Success(response);
    }
}
