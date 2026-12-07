using System.Text;
using SysConsole = System.Console;

namespace PrintedProductsWarehouse.View.Console;

/// <summary>
/// <see cref="IConsole"/> over the system console; styles are shown as colours.
/// </summary>
public sealed class SystemConsole : IConsole
{
    /// <summary>Creates the console and switches output to UTF-8.</summary>
    public SystemConsole()
    {
        SysConsole.OutputEncoding = Encoding.UTF8;
    }

    /// <inheritdoc />
    public string? ReadLine() => SysConsole.ReadLine();

    /// <inheritdoc />
    public void Write(string text, OutputStyle style = OutputStyle.Normal) =>
        WithColour(style, () => SysConsole.Write(text));

    /// <inheritdoc />
    public void WriteLine(string text = "", OutputStyle style = OutputStyle.Normal) =>
        WithColour(style, () => SysConsole.WriteLine(text));

    private static void WithColour(OutputStyle style, Action write)
    {
        ConsoleColor? colour = style switch
        {
            OutputStyle.Heading => ConsoleColor.Cyan,
            OutputStyle.Accent => ConsoleColor.Yellow,
            OutputStyle.Success => ConsoleColor.Green,
            OutputStyle.Error => ConsoleColor.Red,
            OutputStyle.Muted => ConsoleColor.DarkGray,
            _ => null,
        };

        if (colour is null)
        {
            write();
            return;
        }

        var previous = SysConsole.ForegroundColor;
        SysConsole.ForegroundColor = colour.Value;
        try
        {
            write();
        }
        finally
        {
            SysConsole.ForegroundColor = previous;
        }
    }
}
