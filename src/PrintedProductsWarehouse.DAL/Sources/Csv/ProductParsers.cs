using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Csv;

public sealed class BookRecordParser : ProductRecordParser<Book>
{
    protected override int SpecificFieldCount => 5;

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

public sealed class MagazineRecordParser : ProductRecordParser<Magazine>
{
    protected override int SpecificFieldCount => 3;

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

public sealed class NewspaperRecordParser : ProductRecordParser<Newspaper>
{
    protected override int SpecificFieldCount => 3;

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
