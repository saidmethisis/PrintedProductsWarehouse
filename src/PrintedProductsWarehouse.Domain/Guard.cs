namespace PrintedProductsWarehouse.Domain;

/// <summary>
/// Argument checks shared by domain types.
/// </summary>
internal static class Guard
{
    /// <summary>
    /// Returns the trimmed value or throws when it is null, empty or whitespace.
    /// </summary>
    /// <exception cref="ArgumentException">When the value is blank.</exception>
    public static string NotBlank(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{parameterName} must not be empty.", parameterName);
        }

        return value.Trim();
    }
}
