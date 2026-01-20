using FinancialControl.Application.Common;
using FinancialControl.Application.DTOs.Auth;
using FinancialControl.Application.Interfaces;
using FinancialControl.Domain.Entities;
using FinancialControl.Domain.Exceptions;
using FinancialControl.Domain.Interfaces;

namespace FinancialControl.Application.UseCases.Auth;

public class RegisterUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUseCase(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> ExecuteAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<Guid>.Failure("Name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result<Guid>.Failure("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            return Result<Guid>.Failure("Password is required.");

        if (request.Password.Length < 6)
            return Result<Guid>.Failure("Password must be at least 6 characters long.");

        var emailExists = await _userRepository.EmailExistsAsync(request.Email, cancellationToken);

        if (emailExists)
            return Result<Guid>.Failure("Email already in use.");

        try
        {
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            var user = User.Create(request.Name, request.Email, passwordHash);

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (ValidationException ex)
        {
            return Result<Guid>.Failure(ex.Message);
        }
    }
}
