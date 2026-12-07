namespace PrintedProductsWarehouse.View.Console;

public enum OutputStyle
{
    Normal,
    Heading,
    Accent,
    Success,
    Error,
    Muted,
}

/// <summary>
/// Text input and output. Lets the view be tested without a real console.
/// </summary>
public interface IConsole
{
    string? ReadLine();

    void Write(string text, OutputStyle style = OutputStyle.Normal);

    void WriteLine(string text = "", OutputStyle style = OutputStyle.Normal);
}
