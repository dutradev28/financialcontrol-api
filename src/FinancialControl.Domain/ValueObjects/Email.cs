using FinancialControl.Domain.Common;
using FinancialControl.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace FinancialControl.Domain.ValueObjects;

public sealed class Email : ValueObject
{
    public string Value { get; private set; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("Email cannot be empty.");

        email = email.Trim().ToLowerInvariant();

        if (!IsValidEmail(email))
            throw new ValidationException("Invalid email format.");

        return new Email(email);
    }

    private static bool IsValidEmail(string email)
    {
        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        return emailRegex.IsMatch(email);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
