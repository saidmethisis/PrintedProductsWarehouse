using PrintedProductsWarehouse.Main.Logging;

namespace PrintedProductsWarehouse.Tests.Main;

[TestFixture]
public class FileOperationLogTests
{
    private string folder = null!;

    [SetUp]
    public void SetUp()
    {
        folder = Path.Combine(Path.GetTempPath(), $"ppw-log-{Guid.NewGuid():N}");
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Test]
    public void Write_CreatesFolderAndAppendsLines()
    {
        var path = Path.Combine(folder, "nested", "ops.log");
        var log = new FileOperationLog(path, _ => Assert.Fail("No warning expected."));

        log.Write("first");
        log.Write("second");

        Assert.That(File.ReadAllLines(path), Is.EqualTo(new[] { "first", "second" }));
    }

    [Test]
    public void Write_UnwritableFile_WarnsOnceAndStopsLogging()
    {
        // A folder with the log file's name cannot be opened as a file.
        var path = Path.Combine(folder, "ops.log");
        Directory.CreateDirectory(path);
        var warnings = new List<string>();
        var log = new FileOperationLog(path, warnings.Add);

        log.Write("first");
        log.Write("second");

        Assert.Multiple(() =>
        {
            Assert.That(warnings, Has.Count.EqualTo(1));
            Assert.That(warnings[0], Does.Contain("Operation log disabled"));
        });
    }

    [Test]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentException>(() => _ = new FileOperationLog(" ", _ => { }));
            Assert.Throws<ArgumentNullException>(() => _ = new FileOperationLog("a.log", null!));
        });
    }
}
