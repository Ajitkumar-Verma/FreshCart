using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FreshCart.Api.Validation;

/// <summary>Converts model binding errors to safe, field-level messages.</summary>
public static class ModelStateErrors
{
    /// <summary>Collects field messages without exposing exception details.</summary>
    /// <param name="modelState">The request model state.</param>
    /// <param name="fallback">The localized fallback for binding exceptions.</param>
    /// <returns>Messages keyed by camel-case request field.</returns>
    public static IReadOnlyDictionary<string, string[]> Create(ModelStateDictionary modelState, string fallback)
    {
        var result = new Dictionary<string, string[]>();

        foreach (var entry in modelState)
        {
            var field = FieldName(entry.Key);
            if (field is null || entry.Value is null || entry.Value.Errors.Count == 0)
            {
                continue;
            }

            var messages = entry.Value.Errors
                .Select(error => error.Exception is null && !string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? error.ErrorMessage
                    : fallback);

            if (result.TryGetValue(field, out var existing))
            {
                messages = existing.Concat(messages);
            }

            result[field] = messages.Distinct().ToArray();
        }

        return result;
    }

    /// <summary>Normalizes a model-state key to the request property name.</summary>
    /// <param name="key">The model-state key.</param>
    /// <returns>The camel-case field name, or null for a request-wide error.</returns>
    private static string? FieldName(string key)
    {
        var name = key.Split('.').LastOrDefault();
        if (string.IsNullOrWhiteSpace(name) || name == "$")
        {
            return null;
        }

        return JsonNamingPolicy.CamelCase.ConvertName(name);
    }
}