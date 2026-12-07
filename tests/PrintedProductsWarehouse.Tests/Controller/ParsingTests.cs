using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.Controller.Parsing;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Tests.Controller;

[TestFixture]
public class ParsingTests
{
    private static readonly string[] Keys = ["title", "price", "sort", "order"];

    [Test]
    public void CommandArguments_KeysAreCaseInsensitive()
    {
        var arguments = CommandArguments.Parse(["TITLE=Dune"], Keys);

        Assert.That(arguments.Get("title"), Is.EqualTo("Dune"));
    }

    [TestCase("title", "key=value")]
    [TestCase("=Dune", "key=value")]
    [TestCase("color=red", "Unknown parameter")]
    [TestCase("title=", "needs a value")]
    public void CommandArguments_InvalidParameter_Throws(string parameter, string expected)
    {
        var ex = Assert.Throws<InvalidRequestException>(() => CommandArguments.Parse([parameter], Keys));
        Assert.That(ex!.Message, Does.Contain(expected));
    }

    [Test]
    public void CommandArguments_RepeatedKey_Throws()
    {
        Assert.Throws<InvalidRequestException>(() => CommandArguments.Parse(["title=a", "Title=b"], Keys));
    }

    [Test]
    public void CommandArguments_ValueMayContainEqualsSign()
    {
        Assert.That(CommandArguments.Parse(["title=a=b"], Keys).Get("title"), Is.EqualTo("a=b"));
    }

    [TestCase("10;50", 10, 50)]
    [TestCase("10.5;20,5", 10.5, 20.5)]
    [TestCase("7", 7, 7)]
    [TestCase(" 3 ; 9 ", 3, 9)]
    public void ParseDecimalRange_ValidForms(string text, decimal min, decimal max)
    {
        var range = ValueParser.ParseDecimalRange(text, "price");

        Assert.Multiple(() =>
        {
            Assert.That(range.Min, Is.EqualTo(min));
            Assert.That(range.Max, Is.EqualTo(max));
        });
    }

    [Test]
    public void ParseDecimalRange_OpenBounds_UseZeroAndMaximum()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ValueParser.ParseDecimalRange("10;", "price").Max, Is.EqualTo(decimal.MaxValue));
            Assert.That(ValueParser.ParseDecimalRange(";10", "price").Min, Is.Zero);
        });
    }

    [TestCase(";")]
    [TestCase("1;2;3")]
    [TestCase("abc;5")]
    [TestCase("50;10")]
    public void ParseDecimalRange_InvalidForms_Throw(string text)
    {
        Assert.Throws<InvalidRequestException>(() => ValueParser.ParseDecimalRange(text, "price"));
    }

    [Test]
    public void ParseIntRange_RejectsFractions()
    {
        Assert.Throws<InvalidRequestException>(() => ValueParser.ParseIntRange("1.5", "qty"));
    }

    [TestCase("yes", true)]
    [TestCase("TRUE", true)]
    [TestCase("1", true)]
    [TestCase("no", false)]
    [TestCase("0", false)]
    public void ParseFlag_ValidValues(string text, bool expected)
    {
        Assert.That(ValueParser.ParseFlag(text, "instock"), Is.EqualTo(expected));
    }

    [Test]
    public void ParseFlag_InvalidValue_Throws()
    {
        Assert.Throws<InvalidRequestException>(() => ValueParser.ParseFlag("maybe", "instock"));
    }

    [TestCase("book", ProductType.Book)]
    [TestCase("MAGAZINE", ProductType.Magazine)]
    public void ParseEnum_ByNameIgnoringCase(string text, ProductType expected)
    {
        Assert.That(ValueParser.ParseEnum<ProductType>(text, "type"), Is.EqualTo(expected));
    }

    [TestCase("comic")]
    [TestCase("1")]
    [TestCase("book,magazine")]
    [TestCase("")]
    public void ParseEnum_UnknownOrNumeric_Throws(string text)
    {
        var ex = Assert.Throws<InvalidRequestException>(() => ValueParser.ParseEnum<ProductType>(text, "type"));
        Assert.That(ex!.Message, Does.Contain("book, magazine, newspaper"));
    }

    [Test]
    public void ParseCriteria_MapsEveryFilter()
    {
        var arguments = CommandArguments.Parse(
            ["id=BK-1", "title=t", "author=a", "publisher=p", "type=book", "category=science",
             "price=1;2", "qty=3;4", "year=2000", "instock=yes"],
            QueryParser.FilterKeys);

        var criteria = QueryParser.ParseCriteria(arguments);

        Assert.Multiple(() =>
        {
            Assert.That(criteria.Id, Is.EqualTo("BK-1"));
            Assert.That(criteria.Title, Is.EqualTo("t"));
            Assert.That(criteria.Author, Is.EqualTo("a"));
            Assert.That(criteria.Publisher, Is.EqualTo("p"));
            Assert.That(criteria.Type, Is.EqualTo(ProductType.Book));
            Assert.That(criteria.Category, Is.EqualTo(ProductCategory.Science));
            Assert.That(criteria.Price!.Max, Is.EqualTo(2m));
            Assert.That(criteria.Quantity!.Min, Is.EqualTo(3));
            Assert.That(criteria.Year!.Min, Is.EqualTo(2000));
            Assert.That(criteria.InStock, Is.True);
        });
    }

    [Test]
    public void ParseCriteria_NoFilters_IsEmpty()
    {
        var criteria = QueryParser.ParseCriteria(CommandArguments.Parse([], QueryParser.FilterKeys));

        Assert.That(criteria.IsEmpty, Is.True);
    }

    [Test]
    public void ParseSort_Defaults_ToIdAscending()
    {
        var sort = QueryParser.ParseSort(CommandArguments.Parse([], QueryParser.SortKeys));

        Assert.That(sort, Is.EqualTo(SortOptions.Default));
    }

    [TestCase("sort=price", "order=desc", SortField.Price, SortDirection.Descending)]
    [TestCase("sort=QTY", "order=ASC", SortField.Quantity, SortDirection.Ascending)]
    [TestCase("sort=title", "order=asc", SortField.Title, SortDirection.Ascending)]
    public void ParseSort_ValidValues(string sortParameter, string orderParameter, SortField field, SortDirection direction)
    {
        var sort = QueryParser.ParseSort(CommandArguments.Parse([sortParameter, orderParameter], QueryParser.SortKeys));

        Assert.That(sort, Is.EqualTo(new SortOptions(field, direction)));
    }

    [TestCase("sort=color")]
    [TestCase("sort=price,year")]
    [TestCase("order=up")]
    public void ParseSort_InvalidValues_Throw(string parameter)
    {
        var arguments = CommandArguments.Parse([parameter], QueryParser.SortKeys);

        Assert.Throws<InvalidRequestException>(() => QueryParser.ParseSort(arguments));
    }

    [TestCase("instock=yes", true)]
    [TestCase("instock=no", false)]
    public void ParseCriteria_InStock_IsTriState(string parameter, bool expected)
    {
        var criteria = QueryParser.ParseCriteria(CommandArguments.Parse([parameter], QueryParser.FilterKeys));

        Assert.That(criteria.InStock, Is.EqualTo(expected));
    }

    [Test]
    public void ParseCriteria_NoInStock_LeavesStockUnfiltered()
    {
        var criteria = QueryParser.ParseCriteria(CommandArguments.Parse(["title=a"], QueryParser.FilterKeys));

        Assert.That(criteria.InStock, Is.Null);
    }

    [Test]
    public void ParseCriteria_CategoryList_IsRejected()
    {
        var arguments = CommandArguments.Parse(["category=science,education"], QueryParser.FilterKeys);

        Assert.Throws<InvalidRequestException>(() => QueryParser.ParseCriteria(arguments));
    }
}
