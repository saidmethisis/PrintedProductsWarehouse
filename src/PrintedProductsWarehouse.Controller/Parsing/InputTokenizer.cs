using System.Text;

namespace PrintedProductsWarehouse.Controller.Parsing;

/// <summary>
/// Splits a line of input into tokens separated by whitespace.
/// Double quotes group text with spaces: <c>title="war and peace"</c> becomes one token
/// <c>title=war and peace</c>. Quotes may appear anywhere in a token.
/// </summary>
public static class InputTokenizer
{
    private const char Quote = '"';

    /// <summary>
    /// Splits the input.
    /// </summary>
    /// <exception cref="InvalidRequestException">When a quote is not closed.</exception>
    public static IReadOnlyList<string> Tokenize(string? input)
    {
        var tokens = new List<string>();
        if (string.IsNullOrWhiteSpace(input))
        {
            return tokens;
        }

        var current = new StringBuilder();
        var inQuotes = false;
        var hasToken = false;

        foreach (var ch in input)
        {
            if (ch == Quote)
            {
                inQuotes = !inQuotes;
                hasToken = true;
            }
            else if (char.IsWhiteSpace(ch) && !inQuotes)
            {
                if (hasToken)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                    hasToken = false;
                }
            }
            else
            {
                current.Append(ch);
                hasToken = true;
            }
        }

        if (inQuotes)
        {
            throw new InvalidRequestException("Closing quote (\") is missing.");
        }

        if (hasToken)
        {
            tokens.Add(current.ToString());
        }

        return tokens;
    }
}
