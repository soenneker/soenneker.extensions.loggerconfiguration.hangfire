using System;
using Microsoft.Extensions.Configuration;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.LoggerConfiguration.Hangfire.Tests;

public class HangfireLoggerConfigExtensionTests : UnitTest
{
    [Test]
    public void MissingAndDisabledFlagsSkipRegistration()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        HangfireLoggerConfigExtension.AddHangfire(null!, config);
        config["Hangfire:Enabled"] = " false ";
        HangfireLoggerConfigExtension.AddHangfire(null!, config);
    }

    [Test]
    public void InvalidFlagRetainsConfigurationError()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["Hangfire:Enabled"] = "invalid";
        Assert.Throws<InvalidOperationException>(() => HangfireLoggerConfigExtension.AddHangfire(null!, config));
    }
}
