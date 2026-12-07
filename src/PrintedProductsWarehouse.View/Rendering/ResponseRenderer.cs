using System.Globalization;
using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.Controller.Commands;
using PrintedProductsWarehouse.Service.Dto;
using PrintedProductsWarehouse.View.Console;

namespace PrintedProductsWarehouse.View.Rendering;

/// <summary>
/// Presents controller responses on the console.
/// </summary>
public sealed class ResponseRenderer
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    private static readonly TableColumn[] ProductColumns =
    [
        new("ID"),
        new("Type"),
        new("Title", MaxWidth: 34),
        new("Category"),
        new("Publisher", MaxWidth: 22),
        new("Year", Alignment.Right),
        new("Price", Alignment.Right),
        new("Qty", Alignment.Right),
    ];

    private readonly IConsole console;

    /// <summary>Creates a renderer writing to the console.</summary>
    public ResponseRenderer(IConsole console)
    {
        this.console = console ?? throw new ArgumentNullException(nameof(console));
    }

    /// <summary>
    /// Writes the response in the form that suits its kind.
    /// </summary>
    public void Render(Response response)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (!response.Success)
        {
            console.WriteLine($"Error: {response.Message}", OutputStyle.Error);
            return;
        }

        switch (response.Kind)
        {
            case ResponseKind.ProductList:
                RenderProductList(response.Message, response.Products);
                break;
            case ResponseKind.ProductDetails:
                RenderProductDetails(response.Products[0]);
                break;
            case ResponseKind.Summary:
                RenderSummary(response.Summary!);
                break;
            case ResponseKind.Help:
                RenderHelp(response.Message, response.Commands);
                break;
            default:
                console.WriteLine(response.Message, response.IsExit ? OutputStyle.Normal : OutputStyle.Success);
                break;
        }
    }

    private void RenderProductList(string message, IReadOnlyList<ProductDto> products)
    {
        console.WriteLine(message, products.Count == 0 ? OutputStyle.Accent : OutputStyle.Success);
        if (products.Count == 0)
        {
            return;
        }

        var rows = products.Select(p => (IReadOnlyList<string>)
        [
            p.Id,
            p.Type,
            p.Title,
            p.Category,
            p.Publisher,
            p.Year.ToString(Culture),
            FormatMoney(p.Price),
            p.Quantity.ToString(Culture),
        ]);

        var lines = TextTable.Format(ProductColumns, rows);
        console.WriteLine(lines[0], OutputStyle.Heading);
        foreach (var line in lines.Skip(1))
        {
            console.WriteLine(line);
        }
    }

    private void RenderProductDetails(ProductDto product)
    {
        console.WriteLine($"{product.Title} [{product.Id}]", OutputStyle.Heading);

        var fields = new List<(string Name, string Value)>
        {
            ("Type", product.Type),
            ("Category", product.Category),
            ("Publisher", product.Publisher),
            ("Year", product.Year.ToString(Culture)),
        };
        fields.AddRange(product.Details.Select(d => (d.Name, d.Value)));
        fields.Add(("Price", FormatMoney(product.Price)));
        fields.Add(("In stock", product.Quantity == 0 ? "out of stock" : $"{product.Quantity} unit(s)"));
        fields.Add(("Stock value", FormatMoney(product.StockValue)));

        var width = fields.Max(f => f.Name.Length) + 1;
        foreach (var (name, value) in fields)
        {
            console.Write($"  {(name + ":").PadRight(width)} ", OutputStyle.Muted);
            console.WriteLine(value);
        }
    }

    private void RenderSummary(InventorySummaryDto summary)
    {
        console.WriteLine("Inventory summary", OutputStyle.Heading);
        console.WriteLine($"  Titles:        {summary.TotalTitles}");
        console.WriteLine($"  Units:         {summary.TotalUnits}");
        console.WriteLine($"  Stock value:   {FormatMoney(summary.TotalValue)}");
        console.WriteLine(
            $"  Low stock:     {summary.LowStockCount} {DescribeLowStockLimit(summary.LowStockThreshold)}",
            summary.LowStockCount > 0 ? OutputStyle.Accent : OutputStyle.Normal);
        console.WriteLine(
            $"  Out of stock:  {summary.OutOfStockCount}",
            summary.OutOfStockCount > 0 ? OutputStyle.Accent : OutputStyle.Normal);

        if (summary.ByType.Count == 0)
        {
            return;
        }

        console.WriteLine();
        var lines = TextTable.Format(
            [new("Type"), new("Titles", Alignment.Right), new("Units", Alignment.Right), new("Value", Alignment.Right)],
            summary.ByType.Select(t => (IReadOnlyList<string>)
                [t.Type, t.Titles.ToString(Culture), t.Units.ToString(Culture), FormatMoney(t.Value)]));

        console.WriteLine("  " + lines[0], OutputStyle.Heading);
        foreach (var line in lines.Skip(1))
        {
            console.WriteLine("  " + line);
        }
    }

    private void RenderHelp(string message, IReadOnlyList<CommandInfo> commands)
    {
        console.WriteLine(message, OutputStyle.Heading);
        foreach (var command in commands)
        {
            console.WriteLine($"  {command.Usage}", OutputStyle.Accent);
            console.WriteLine($"      {command.Description}");
        }
    }

    private static string DescribeLowStockLimit(int threshold) =>
        threshold == 0 ? "(threshold 0: not tracked)" : threshold == 1 ? "(1 unit)" : $"(1–{threshold} units)";

    private static string FormatMoney(decimal amount) => amount.ToString("#,0.00", Culture);
}
