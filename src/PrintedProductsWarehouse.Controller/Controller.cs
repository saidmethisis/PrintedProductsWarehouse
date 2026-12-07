using PrintedProductsWarehouse.Controller.Commands;
using PrintedProductsWarehouse.Controller.Parsing;
using PrintedProductsWarehouse.Service.Factory;

namespace PrintedProductsWarehouse.Controller;

/// <summary>
/// Front controller: parses input, picks the command and returns its response.
/// </summary>
public sealed class Controller : IController
{
    private readonly CommandProvider provider;

    /// <summary>Creates a controller whose commands use services from the factory.</summary>
    public Controller(IServiceFactory serviceFactory)
        : this(new CommandProvider(serviceFactory ?? throw new ArgumentNullException(nameof(serviceFactory))))
    {
    }

    /// <summary>Creates a controller over a ready command provider.</summary>
    public Controller(CommandProvider provider)
    {
        this.provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    /// <inheritdoc />
    public Request GetRequest(string? input)
    {
        var tokens = InputTokenizer.Tokenize(input);
        return tokens.Count == 0
            ? new Request(string.Empty)
            : new Request(tokens[0], tokens.Skip(1));
    }

    /// <inheritdoc />
    public Response Execute(Request request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.IsEmpty)
        {
            return Response.Error("Please enter a command. Type 'help' to see the available commands.");
        }

        try
        {
            return provider.GetCommand(request.Command).Execute(request);
        }
        catch (Exception ex)
        {
            // Last line of defence: an unexpected error must not crash the application.
            return Response.Error($"Unexpected error: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public Response Execute(string? input)
    {
        Request request;
        try
        {
            request = GetRequest(input);
        }
        catch (InvalidRequestException ex)
        {
            return Response.Error(ex.Message);
        }

        return Execute(request);
    }
}
