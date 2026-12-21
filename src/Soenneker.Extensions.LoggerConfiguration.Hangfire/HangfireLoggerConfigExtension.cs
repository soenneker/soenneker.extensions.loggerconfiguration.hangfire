using Hangfire.Console.Extensions.Serilog;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Soenneker.Extensions.Configuration.Logging;

namespace Soenneker.Extensions.LoggerConfiguration.Hangfire;

/// <summary>
/// Serilog LoggerConfiguration extension methods related to Hangfire
/// </summary>
public static class HangfireLoggerConfigExtension
{
    /// <summary>
    /// Adds the Hangfire sink unless the config says that we shouldn't
    /// </summary>
    public static void AddHangfire(this Serilog.LoggerConfiguration loggerConfig, IConfiguration config)
    {
        const string key = "Hangfire:Enabled";
        string? setting = config[key];
        if (setting is null)
            return;

        if (!bool.TryParse(setting, out bool enabled))
            enabled = config.GetValue<bool>(key);

        if (!enabled)
            return;

        ConfigureSink(loggerConfig, config.GetLogEventLevel());
    }

    private static void ConfigureSink(Serilog.LoggerConfiguration loggerConfig, LogEventLevel logEventLevel)
    {

        loggerConfig.Enrich.WithHangfireContext();
        loggerConfig.WriteTo.Async(a => a.Hangfire(restrictedToMinimumLevel: logEventLevel));
    }
}