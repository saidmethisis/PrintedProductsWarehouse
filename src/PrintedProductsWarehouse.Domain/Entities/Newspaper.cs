namespace PrintedProductsWarehouse.Domain.Entities;

public sealed class Newspaper : PrintedProduct
{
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

    public DateOnly IssueDate { get; }

    public Periodicity Periodicity { get; }

    public string Language { get; }

    public override ProductType Type => ProductType.Newspaper;
}
