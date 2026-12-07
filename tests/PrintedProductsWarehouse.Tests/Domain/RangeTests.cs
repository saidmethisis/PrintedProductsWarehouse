using PrintedProductsWarehouse.Domain.ValueObjects;

namespace PrintedProductsWarehouse.Tests.Domain;

[TestFixture]
public class RangeTests
{
    [TestCase(10, true)]
    [TestCase(15, true)]
    [TestCase(20, true)]
    [TestCase(9, false)]
    [TestCase(21, false)]
    public void Contains_ChecksBoundsInclusively(int value, bool expected)
    {
        var range = new Range<int>(10, 20);

        Assert.That(range.Contains(value), Is.EqualTo(expected));
    }

    [Test]
    public void Constructor_MinGreaterThanMax_Throws()
    {
        Assert.Throws<ArgumentException>(() => _ = new Range<decimal>(5m, 1m));
    }

    [Test]
    public void Constructor_EqualBounds_IsSingleValueRange()
    {
        var range = new Range<int>(2020, 2020);

        Assert.Multiple(() =>
        {
            Assert.That(range.Contains(2020), Is.True);
            Assert.That(range.Contains(2021), Is.False);
        });
    }

    [Test]
    public void Ranges_WithSameBounds_AreEqual()
    {
        var first = new Range<int>(1, 2);
        var second = new Range<int>(1, 2);

        Assert.That(second, Is.EqualTo(first));
    }
}
