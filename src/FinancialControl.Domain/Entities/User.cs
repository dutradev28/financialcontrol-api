using FinancialControl.Domain.Common;
using FinancialControl.Domain.ValueObjects;
using FinancialControl.Domain.Exceptions;

namespace FinancialControl.Domain.Entities;

public class User : Entity
{
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsActive { get; private set; }

    private User() : base()
    {
        Name = string.Empty;
        Email = null!;
        PasswordHash = string.Empty;
        IsActive = true;
    }

    private User(string name, Email email, string passwordHash) : base()
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        IsActive = true;
    }

    public static User Create(string name, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Name cannot be empty.");

        if (name.Length < 3)
            throw new ValidationException("Name must be at least 3 characters long.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ValidationException("Password hash cannot be empty.");

        var emailVO = Email.Create(email);

        return new User(name, emailVO, passwordHash);
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Name cannot be empty.");

        if (name.Length < 3)
            throw new ValidationException("Name must be at least 3 characters long.");

        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEmail(string email)
    {
        Email = Email.Create(email);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ValidationException("Password hash cannot be empty.");

        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
