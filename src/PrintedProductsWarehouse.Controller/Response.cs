using PrintedProductsWarehouse.Controller.Commands;
using PrintedProductsWarehouse.Service.Dto;

namespace PrintedProductsWarehouse.Controller;

public enum ResponseKind
{
    Message,

    ProductList,

    ProductDetails,

    Summary,

    Help,
}

public sealed class Response
{
    private Response(bool success, string message, ResponseKind kind)
    {
        Success = success;
        Message = message;
        Kind = kind;
    }

    public bool Success { get; }

    public string Message { get; }

    public ResponseKind Kind { get; }

    public IReadOnlyList<ProductDto> Products { get; private init; } = [];

    public InventorySummaryDto? Summary { get; private init; }

    public IReadOnlyList<CommandInfo> Commands { get; private init; } = [];

    public bool IsExit { get; private init; }

    public static Response Info(string message) => new(true, message, ResponseKind.Message);

    public static Response Error(string message) => new(false, message, ResponseKind.Message);

    public static Response ProductList(string message, IReadOnlyList<ProductDto> products) =>
        new(true, message, ResponseKind.ProductList) { Products = products ?? throw new ArgumentNullException(nameof(products)) };

    public static Response ProductDetails(ProductDto product) =>
        new(true, string.Empty, ResponseKind.ProductDetails) { Products = [product ?? throw new ArgumentNullException(nameof(product))] };

    public static Response SummaryOf(InventorySummaryDto summary) =>
        new(true, string.Empty, ResponseKind.Summary) { Summary = summary ?? throw new ArgumentNullException(nameof(summary)) };

    public static Response Help(string message, IReadOnlyList<CommandInfo> commands) =>
        new(true, message, ResponseKind.Help) { Commands = commands ?? throw new ArgumentNullException(nameof(commands)) };

    public static Response Exit(string message) => new(true, message, ResponseKind.Message) { IsExit = true };
}
