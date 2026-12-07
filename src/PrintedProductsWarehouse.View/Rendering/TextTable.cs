using System.Text;

namespace PrintedProductsWarehouse.View.Rendering;

/// <summary>
/// Horizontal alignment of a table column.
/// </summary>
public enum Alignment
{
    Left,
    Right,
}

/// <summary>
/// Column of a <see cref="TextTable"/>.
/// </summary>
/// <param name="Header">Header text.</param>
/// <param name="Alignment">Alignment of the cells.</param>
/// <param name="MaxWidth">Longer cells are cut and end with "…".</param>
public sealed record TableColumn(string Header, Alignment Alignment = Alignment.Left, int MaxWidth = 40);

/// <summary>
/// Formats rows as a plain-text table with a header and a separator line.
/// </summary>
public static class TextTable
{
    private const string ColumnGap = "  ";
    private const char Ellipsis = '…';

    /// <summary>
    /// Formats the table.
    /// </summary>
    /// <returns>Header line, separator line and one line per row.</returns>
    /// <exception cref="ArgumentException">When a row has a different number of cells than there are columns.</exception>
    public static IReadOnlyList<string> Format(IReadOnlyList<TableColumn> columns, IEnumerable<IReadOnlyList<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);

        var cells = rows.Select(row =>
        {
            if (row.Count != columns.Count)
            {
                throw new ArgumentException($"Each row must have {columns.Count} cells, but one has {row.Count}.", nameof(rows));
            }

            return row.Select((cell, i) => Truncate(cell, columns[i].MaxWidth)).ToArray();
        }).ToList();

        var widths = columns
            .Select((column, i) => cells.Select(row => row[i].Length).Append(column.Header.Length).Max())
            .ToArray();

        var lines = new List<string>(cells.Count + 2)
        {
            Join(columns.Select(c => c.Header).ToArray(), columns, widths),
            string.Join(ColumnGap, widths.Select(w => new string('-', w))),
        };
        lines.AddRange(cells.Select(row => Join(row, columns, widths)));

        return lines;
    }

    private static string Truncate(string text, int maxWidth) =>
        text.Length <= maxWidth ? text : text[..(maxWidth - 1)] + Ellipsis;

    private static string Join(IReadOnlyList<string> row, IReadOnlyList<TableColumn> columns, int[] widths)
    {
        var line = new StringBuilder();
        for (var i = 0; i < row.Count; i++)
        {
            if (i > 0)
            {
                line.Append(ColumnGap);
            }

            line.Append(columns[i].Alignment == Alignment.Right ? row[i].PadLeft(widths[i]) : row[i].PadRight(widths[i]));
        }

        return line.ToString().TrimEnd();
    }
}
