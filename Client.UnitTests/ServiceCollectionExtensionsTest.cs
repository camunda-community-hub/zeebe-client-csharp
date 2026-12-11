using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Zeebe.Client.Api.Builder;

namespace Zeebe.Client;

[TestFixture]
public class ServiceCollectionExtensionsTest
{
    [Test]
    public void ShouldRegisterAllBuilders()
    {
        var serviceProvider = new ServiceCollection().AddZeebeBuilders().BuildServiceProvider();

        Assert.That(serviceProvider.GetService<IZeebeClientBuilder>(), Is.Not.Null);
        Assert.That(serviceProvider.GetService<ICamundaCloudTokenProviderBuilder>(), Is.Not.Null);
        Assert.That(serviceProvider.GetService<ICamundaCloudClientBuilder>(), Is.Not.Null);
    }

    [Test]
    public void ShouldResolveCamundaCloudClientBuilderWithoutLoggerFactory()
    {
        var serviceProvider = new ServiceCollection().AddZeebeBuilders().BuildServiceProvider();

        var builder = serviceProvider.GetRequiredService<ICamundaCloudClientBuilder>();

        Assert.That(GetLoggerFactory(builder), Is.Null);
    }

    [Test]
    public void ShouldResolveCamundaCloudClientBuilderWithLoggerFactory()
    {
        var serviceProvider = new ServiceCollection()
            .AddLogging()
            .AddZeebeBuilders()
            .BuildServiceProvider();

        var builder = serviceProvider.GetRequiredService<ICamundaCloudClientBuilder>();

        Assert.That(GetLoggerFactory(builder), Is.SameAs(serviceProvider.GetRequiredService<ILoggerFactory>()));
    }

    private static ILoggerFactory GetLoggerFactory(ICamundaCloudClientBuilder builder)
    {
        var field = builder.GetType()
            .GetField("loggerFactory", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null, "expected the builder to hold a logger factory");
        return (ILoggerFactory)field.GetValue(builder);
    }
}
