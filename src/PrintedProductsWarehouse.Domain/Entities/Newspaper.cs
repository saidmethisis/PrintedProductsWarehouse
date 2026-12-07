namespace PrintedProductsWarehouse.Domain.Entities;

/// <summary>
/// A newspaper issue: has an issue date, a periodicity and a language.
/// </summary>
public sealed class Newspaper : PrintedProduct
{
    /// <summary>
    /// Creates a newspaper issue. The publication year is taken from <paramref name="issueDate"/>.
    /// </summary>
    /// <exception cref="ArgumentException">When any value is missing or out of range.</exception>
    public Newspaper(
        string id,
        string title,
        ProductCategory category,
        string publisher,
        decimal price,
        int quantity,
        DateOnly issueDate,
        Periodicity periodicity,
        string language)
        : base(id, title, category, publisher, issueDate.Year, price, quantity)
    {
        if (issueDate > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException($"Issue date cannot be in the future, but was {issueDate:yyyy-MM-dd}.", nameof(issueDate));
        }

        if (!Enum.IsDefined(periodicity))
        {
            throw new ArgumentException($"Unknown periodicity: {periodicity}.", nameof(periodicity));
        }

        IssueDate = issueDate;
        Periodicity = periodicity;
        Language = Guard.NotBlank(language, nameof(language));
    }

    /// <summary>Date of the issue.</summary>
    public DateOnly IssueDate { get; }

    /// <summary>How often the newspaper is published.</summary>
    public Periodicity Periodicity { get; }

    /// <summary>Language of the newspaper.</summary>
    public string Language { get; }

    /// <inheritdoc />
    public override ProductType Type => ProductType.Newspaper;
}
