using System.Buffers.Text;

namespace FreshCart.Common.Validation;

/// <summary>Requires a string to be valid standard Base64 text (with padding), so the file bytes can be decoded safely.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class Base64ContentAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is not string text || text.Length == 0 || Base64.IsValid(text);
    }
}
