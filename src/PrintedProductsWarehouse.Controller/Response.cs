using PrintedProductsWarehouse.Controller.Commands;
using PrintedProductsWarehouse.Service.Dto;

namespace PrintedProductsWarehouse.Controller;

/// <summary>
/// What a response carries, so the view knows how to present it.
/// </summary>
public enum ResponseKind
{
    /// <summary>Only a message.</summary>
    Message,

    /// <summary>A list of products.</summary>
    ProductList,

    /// <summary>Full details of one product.</summary>
    ProductDetails,

    /// <summary>Inventory totals.</summary>
    Summary,

    /// <summary>The list of available commands.</summary>
    Help,
}

/// <summary>
/// Result of executing a command. Created through the static factory methods.
/// </summary>
public sealed class Response
{
    private Response(bool success, string message, ResponseKind kind)
    {
        Success = success;
        Message = message;
        Kind = kind;
    }

    /// <summary>Whether the command succeeded.</summary>
    public bool Success { get; }

    /// <summary>Message for the user.</summary>
    public string Message { get; }

    /// <summary>What the response carries.</summary>
    public ResponseKind Kind { get; }

    /// <summary>Products for <see cref="ResponseKind.ProductList"/> and <see cref="ResponseKind.ProductDetails"/>.</summary>
    public IReadOnlyList<ProductDto> Products { get; private init; } = [];

    /// <summary>Totals for <see cref="ResponseKind.Summary"/>.</summary>
    public InventorySummaryDto? Summary { get; private init; }

    /// <summary>Commands for <see cref="ResponseKind.Help"/>.</summary>
    public IReadOnlyList<CommandInfo> Commands { get; private init; } = [];

    /// <summary>Whether the application should stop after showing this response.</summary>
    public bool IsExit { get; private init; }

    /// <summary>Successful response with a message only.</summary>
    public static Response Info(string message) => new(true, message, ResponseKind.Message);

    /// <summary>Failed response with an explanation for the user.</summary>
    public static Response Error(string message) => new(false, message, ResponseKind.Message);

    /// <summary>Successful response with a list of products (possibly empty).</summary>
    public static Response ProductList(string message, IReadOnlyList<ProductDto> products) =>
        new(true, message, ResponseKind.ProductList) { Products = products ?? throw new ArgumentNullException(nameof(products)) };

    /// <summary>Successful response with the details of one product.</summary>
    public static Response ProductDetails(ProductDto product) =>
        new(true, string.Empty, ResponseKind.ProductDetails) { Products = [product ?? throw new ArgumentNullException(nameof(product))] };

    /// <summary>Successful response with inventory totals.</summary>
    public static Response SummaryOf(InventorySummaryDto summary) =>
        new(true, string.Empty, ResponseKind.Summary) { Summary = summary ?? throw new ArgumentNullException(nameof(summary)) };

    /// <summary>Successful response with the list of commands.</summary>
    public static Response Help(string message, IReadOnlyList<CommandInfo> commands) =>
        new(true, message, ResponseKind.Help) { Commands = commands ?? throw new ArgumentNullException(nameof(commands)) };

    /// <summary>Response telling the application to stop.</summary>
    public static Response Exit(string message) => new(true, message, ResponseKind.Message) { IsExit = true };
}
