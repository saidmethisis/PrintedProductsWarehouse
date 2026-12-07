using PrintedProductsWarehouse.View.Rendering;

namespace PrintedProductsWarehouse.Tests.View;

[TestFixture]
public class TextTableTests
{
    [Test]
    public void Format_AlignsColumnsToWidestCell()
    {
        var lines = TextTable.Format(
            [new("Name"), new("Qty", Alignment.Right)],
            [["Dune", "5"], ["Clean Code", "120"]]);

        Assert.That(lines, Is.EqualTo(new[]
        {
            "Name        Qty",
            "----------  ---",
            "Dune          5",
            "Clean Code  120",
        }));
    }

    [Test]
    public void Format_LongCell_IsTruncatedWithEllipsis()
    {
        var lines = TextTable.Format([new("Title", MaxWidth: 6)], [["Harry Potter"]]);

        Assert.That(lines[2], Is.EqualTo("Harry…"));
    }

    [Test]
    public void Format_NoRows_ReturnsHeaderAndSeparator()
    {
        Assert.That(TextTable.Format([new("A")], []), Has.Count.EqualTo(2));
    }

    [Test]
    public void Format_RowWithWrongCellCount_Throws()
    {
        Assert.Throws<ArgumentException>(() => TextTable.Format([new("A"), new("B")], [["only one"]]));
    }
}
