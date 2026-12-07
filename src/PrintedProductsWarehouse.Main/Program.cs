using PrintedProductsWarehouse.Main;
using PrintedProductsWarehouse.Main.Config;
using PrintedProductsWarehouse.View.Console;

// Entry point. Optional argument: name of the configuration file in the Resources folder
// without extension, for example "app-json". Defaults to "app".
const string DefaultConfiguration = "app";

var console = new SystemConsole();
var configurationName = args.Length > 0 ? args[0] : DefaultConfiguration;
var baseDirectory = AppContext.BaseDirectory;
var configurationPath = Path.Combine(baseDirectory, "Resources", $"{configurationName}.properties");

try
{
    var configuration = ConfigurationManager.Load(configurationPath);
    var view = new Startup(configuration, baseDirectory).CreateView(console);
    view.Start();
    return 0;
}
catch (ConfigurationException ex)
{
    console.WriteLine($"Configuration error: {ex.Message}", OutputStyle.Error);
    console.WriteLine("Fix the configuration file and start the application again.");
    return 2;
}
catch (Exception ex)
{
    console.WriteLine($"Critical error: {ex.Message}", OutputStyle.Error);
    console.WriteLine(ex.ToString(), OutputStyle.Muted);
    return 1;
}
