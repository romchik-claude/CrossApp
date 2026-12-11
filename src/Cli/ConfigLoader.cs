using Core.Configuration;
using Microsoft.Extensions.Configuration;

namespace Cli;

internal static class ConfigLoader
{
    public static IConfiguration Build()
    {
        string envName = Environment.GetEnvironmentVariable("CROSSAPP_ENVIRONMENT") ?? "Development";
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"appsettings.{envName}.json", optional: true, reloadOnChange: false)
            .AddUserSecrets(typeof(ConfigLoader).Assembly, optional: true)
            .AddEnvironmentVariables(prefix: "CROSSAPP_")
            .Build();
    }

    public static AppOptions LoadOptions(IConfiguration config)
    {
        AppOptions options = config.Get<AppOptions>() ?? new AppOptions();

        // Проста змінна CROSSAPP_DATA_PATH перекриває розділ Storage:DataPath.
        string? legacy = Environment.GetEnvironmentVariable("CROSSAPP_DATA_PATH");
        if (string.IsNullOrWhiteSpace(legacy))
            return options;

        return new AppOptions
        {
            EnvironmentName = options.EnvironmentName,
            Storage = new StorageOptions { DataPath = legacy, FileName = options.Storage.FileName },
            Orders = options.Orders,
            Logging = options.Logging
        };
    }
}
