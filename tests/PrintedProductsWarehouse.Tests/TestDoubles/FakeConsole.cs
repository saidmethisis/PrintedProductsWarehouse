using System.Text;
using PrintedProductsWarehouse.View.Console;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// Console with scripted input that records the output and its styles.
/// </summary>
internal sealed class FakeConsole(params string[] input) : IConsole
{
    private readonly Queue<string> input = new(input);
    private readonly StringBuilder output = new();

    public string Output => output.ToString();

    public List<(string Text, OutputStyle Style)> Writes { get; } = [];

    public string? ReadLine() => input.Count > 0 ? input.Dequeue() : null;

    public void Write(string text, OutputStyle style = OutputStyle.Normal)
    {
        output.Append(text);
        Writes.Add((text, style));
    }

    public void WriteLine(string text = "", OutputStyle style = OutputStyle.Normal)
    {
        output.AppendLine(text);
        Writes.Add((text, style));
    }
}
