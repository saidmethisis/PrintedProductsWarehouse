using System.Text;

namespace PrintedProductsWarehouse.View.Rendering;

public enum Alignment
{
    Left,
    Right,
}

public sealed record TableColumn(string Header, Alignment Alignment = Alignment.Left, int MaxWidth = 40);

public static class TextTable
{
    private const string ColumnGap = "  ";
    private const char Ellipsis = '…';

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
