using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.Controller.Parsing;

namespace PrintedProductsWarehouse.Tests.Controller;

[TestFixture]
public class InputTokenizerTests
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("   \t ")]
    public void Tokenize_BlankInput_ReturnsNoTokens(string? input)
    {
        Assert.That(InputTokenizer.Tokenize(input), Is.Empty);
    }

    [Test]
    public void Tokenize_SplitsOnAnyWhitespace()
    {
        Assert.That(InputTokenizer.Tokenize("  find   type=book\tsort=price "),
            Is.EqualTo(new[] { "find", "type=book", "sort=price" }));
    }

    [Test]
    public void Tokenize_QuotedValue_KeepsSpaces()
    {
        Assert.That(InputTokenizer.Tokenize("find title=\"war and peace\" year=1869"),
            Is.EqualTo(new[] { "find", "title=war and peace", "year=1869" }));
    }

    [Test]
    public void Tokenize_WholeTokenQuoted_RemovesQuotes()
    {
        Assert.That(InputTokenizer.Tokenize("find \"title=a b\""), Is.EqualTo(new[] { "find", "title=a b" }));
    }

    [Test]
    public void Tokenize_EmptyQuotes_GiveEmptyToken()
    {
        Assert.That(InputTokenizer.Tokenize("show \"\""), Is.EqualTo(new[] { "show", "" }));
    }

    [Test]
    public void Tokenize_UnclosedQuote_Throws()
    {
        Assert.Throws<InvalidRequestException>(() => InputTokenizer.Tokenize("find title=\"war and"));
    }
}
