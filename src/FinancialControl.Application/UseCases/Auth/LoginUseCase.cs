using FinancialControl.Application.Common;
using FinancialControl.Application.DTOs.Auth;
using FinancialControl.Application.Interfaces;
using FinancialControl.Domain.Interfaces;

namespace FinancialControl.Application.UseCases.Auth;

public class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginUseCase(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<LoginResponse>> ExecuteAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return Result<LoginResponse>.Failure("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            return Result<LoginResponse>.Failure("Password is required.");

        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user == null)
            return Result<LoginResponse>.Failure("Invalid credentials.");

        if (!user.IsActive)
            return Result<LoginResponse>.Failure("User account is inactive.");

        var isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);

        if (!isPasswordValid)
            return Result<LoginResponse>.Failure("Invalid credentials.");

        var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email.Value, user.Name);

        var response = new LoginResponse(
            user.Id,
            user.Name,
            user.Email.Value,
            token
        );

        return Result<LoginResponse>.Success(response);
    }
}
