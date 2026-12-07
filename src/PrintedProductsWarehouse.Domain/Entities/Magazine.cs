namespace PrintedProductsWarehouse.Domain.Entities;

public sealed class Magazine : PrintedProduct
{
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

    public int IssueNumber { get; }

    public Periodicity Periodicity { get; }

    public override ProductType Type => ProductType.Magazine;
}
