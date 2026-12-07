using PrintedProductsWarehouse.Main.Config;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Main;

[TestFixture]
public class ConfigurationManagerTests
{
    [Test]
    public void Parse_NoLines_ReturnsDefaults()
    {
        Assert.That(ConfigurationManager.Parse([]), Is.EqualTo(new AppConfiguration()));
    }

    [Test]
    public void Parse_ReadsEverySetting()
    {
        var config = ConfigurationManager.Parse(
        [
            "# comment",
            "",
            "app.name = Test Warehouse",
            "app.version=2.0",
            "app.created=2026-01-15",
            "developer.name=Jane",
            "developer.email=jane@example.com",
            "source.format=JSON",
            "source.directory=Files",
            "source.books=b.json",
            "source.magazines=m.json",
            "source.newspapers=n.json",
            "cache.enabled=false",
            "stock.lowThreshold=10",
            "log.enabled=true",
            "log.file=out/ops.log",
        ]);

        Assert.That(config, Is.EqualTo(new AppConfiguration
        {
            AppName = "Test Warehouse",
            AppVersion = "2.0",
            CreatedOn = new DateOnly(2026, 1, 15),
            DeveloperName = "Jane",
            DeveloperEmail = "jane@example.com",
            DataFormat = DataFormat.Json,
            DataDirectory = "Files",
            BooksFile = "b.json",
            MagazinesFile = "m.json",
            NewspapersFile = "n.json",
            CacheEnabled = false,
            LowStockThreshold = 10,
            LogEnabled = true,
            LogFile = "out/ops.log",
        }));
    }

    [TestCase("no separator", "key=value")]
    [TestCase("color=red", "unknown setting")]
    [TestCase("app.name=", "no value")]
    [TestCase("source.format=xml", "csv or json")]
    [TestCase("source.format=1", "csv or json")]
    [TestCase("source.format=csv,json", "csv or json")]
    [TestCase("cache.enabled=maybe", "true or false")]
    [TestCase("log.enabled=sometimes", "true or false")]
    [TestCase("stock.lowThreshold=-1", "non-negative")]
    [TestCase("app.created=07.12.2026", "yyyy-MM-dd")]
    public void Parse_InvalidLine_ThrowsWithLineNumber(string line, string expected)
    {
        var ex = Assert.Throws<ConfigurationException>(() => ConfigurationManager.Parse(["# header", line], "app.properties"));

        Assert.That(ex!.Message, Does.Contain("app.properties, line 2").And.Contain(expected));
    }

    [Test]
    public void Parse_RepeatedKey_Throws()
    {
        Assert.Throws<ConfigurationException>(() => ConfigurationManager.Parse(["app.name=A", "APP.NAME=B"]));
    }

    [Test]
    public void Load_MissingFile_Throws()
    {
        var ex = Assert.Throws<ConfigurationException>(() => ConfigurationManager.Load("no-such-file.properties"));

        Assert.That(ex!.Message, Does.Contain("not found"));
    }

    [Test]
    public void Load_ReadsFile()
    {
        using var file = new TempFile("app.name=From File\n", ".properties");

        Assert.That(ConfigurationManager.Load(file.Path).AppName, Is.EqualTo("From File"));
    }
}
