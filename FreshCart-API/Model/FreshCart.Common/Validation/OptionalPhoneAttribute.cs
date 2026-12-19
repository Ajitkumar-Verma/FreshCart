using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Validation;
[AttributeUsage(AttributeTargets.Property)]
public sealed class OptionalPhoneAttribute : ValidationAttribute
{
    private static readonly PhoneAttribute PhoneValidator = new();
    public override bool IsValid(object? value)
    {
        return value is null || value is string phone && (string.IsNullOrWhiteSpace(phone) || PhoneValidator.IsValid(phone));
    }
}
