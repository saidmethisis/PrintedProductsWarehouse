using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Csv;

/// <summary>
/// Parses book records:
/// <c>Id;Title;Category;Publisher;Price;Quantity;Year;Author;Isbn;Pages;Cover</c>.
/// </summary>
public sealed class BookRecordParser : ProductRecordParser<Book>
{
    /// <inheritdoc />
    protected override int SpecificFieldCount => 5;

    /// <inheritdoc />
    protected override Book Create(CommonFields common, FieldReader specific) =>
        new(
            common.Id,
            common.Title,
            common.Category,
            common.Publisher,
            year: specific.Int("Year"),
            common.Price,
            common.Quantity,
            author: specific.Text(),
            isbn: specific.Text(),
            pageCount: specific.Int("Pages"),
            coverType: specific.Enum<CoverType>("Cover"));
}

/// <summary>
/// Parses magazine records:
/// <c>Id;Title;Category;Publisher;Price;Quantity;Year;Issue;Periodicity</c>.
/// </summary>
public sealed class MagazineRecordParser : ProductRecordParser<Magazine>
{
    /// <inheritdoc />
    protected override int SpecificFieldCount => 3;

    /// <inheritdoc />
    protected override Magazine Create(CommonFields common, FieldReader specific) =>
        new(
            common.Id,
            common.Title,
            common.Category,
            common.Publisher,
            year: specific.Int("Year"),
            common.Price,
            common.Quantity,
            issueNumber: specific.Int("Issue"),
            periodicity: specific.Enum<Periodicity>("Periodicity"));
}

/// <summary>
/// Parses newspaper records:
/// <c>Id;Title;Category;Publisher;Price;Quantity;IssueDate;Periodicity;Language</c>.
/// </summary>
public sealed class NewspaperRecordParser : ProductRecordParser<Newspaper>
{
    /// <inheritdoc />
    protected override int SpecificFieldCount => 3;

    /// <inheritdoc />
    protected override Newspaper Create(CommonFields common, FieldReader specific) =>
        new(
            common.Id,
            common.Title,
            common.Category,
            common.Publisher,
            common.Price,
            common.Quantity,
            issueDate: specific.Date("IssueDate"),
            periodicity: specific.Enum<Periodicity>("Periodicity"),
            language: specific.Text());
}
