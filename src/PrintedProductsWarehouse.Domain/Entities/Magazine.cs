namespace PrintedProductsWarehouse.Domain.Entities;

/// <summary>
/// A magazine issue: has an issue number and a periodicity.
/// </summary>
public sealed class Magazine : PrintedProduct
{
    /// <summary>
    /// Creates a magazine issue.
    /// </summary>
    /// <exception cref="ArgumentException">When any value is missing or out of range.</exception>
    public Magazine(
        string id,
        string title,
        ProductCategory category,
        string publisher,
        int year,
        decimal price,
        int quantity,
        int issueNumber,
        Periodicity periodicity)
        : base(id, title, category, publisher, year, price, quantity)
    {
        if (issueNumber <= 0)
        {
            throw new ArgumentException($"Issue number must be positive, but was {issueNumber}.", nameof(issueNumber));
        }

        if (!Enum.IsDefined(periodicity))
        {
            throw new ArgumentException($"Unknown periodicity: {periodicity}.", nameof(periodicity));
        }

        IssueNumber = issueNumber;
        Periodicity = periodicity;
    }

    /// <summary>Number of the issue within the year.</summary>
    public int IssueNumber { get; }

    /// <summary>How often the magazine is published.</summary>
    public Periodicity Periodicity { get; }

    /// <inheritdoc />
    public override ProductType Type => ProductType.Magazine;
}
