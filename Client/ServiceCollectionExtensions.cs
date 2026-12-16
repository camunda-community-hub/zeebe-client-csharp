using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Zeebe.Client.Api.Builder;
using Zeebe.Client.Impl.Builder;

namespace Zeebe.Client;

public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Adds the Zeebe builders to the IServiceCollection.
    /// </summary>
    /// <param name="services">the collection where the zeebe services are appended.</param>
    /// <returns>the service collection.</returns>
    public static IServiceCollection AddZeebeBuilders(this IServiceCollection services)
    {
        _ = services.AddTransient(serviceProvider =>
        {
            var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
            return ZeebeClient.Builder().UseLoggerFactory(loggerFactory);
        });
        _ = services.AddTransient(serviceProvider =>
        {
            var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
            return CamundaCloudTokenProvider.Builder().UseLoggerFactory(loggerFactory);
        });
        _ = services.AddTransient<ICamundaCloudClientBuilder>(serviceProvider =>
        {
            var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
            var builder = CamundaCloudClientBuilder.Builder();

            // UseLoggerFactory is only declared on the final step of the fluent builder interface,
            // but Builder() always returns an instance which implements it.
            _ = ((ICamundaCloudClientBuilderFinalStep)builder).UseLoggerFactory(loggerFactory);
            return builder;
        });
        return services;
    }
}