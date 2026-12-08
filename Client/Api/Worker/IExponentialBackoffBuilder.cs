using System;

namespace Zeebe.Client.Api.Worker;

public interface IExponentialBackoffBuilder
{
    /// <summary>
    /// Sets the maximum retry delay. Default is 5000ms.
    /// </summary>
    /// <param name="maxDelay">the maximum retry delay.</param>
    /// <returns>the builder to configure the exponential backoff.</returns>
    IExponentialBackoffBuilder MaxDelay(TimeSpan maxDelay);

    /// <summary>
    /// Sets the minimum retry delay. Default is 50ms.
    /// </summary>
    /// <param name="minDelay">the minimum retry delay.</param>
    /// <returns>the builder to configure the exponential backoff.</returns>
    IExponentialBackoffBuilder MinDelay(TimeSpan minDelay);

    /// <summary>
    /// Sets the multiplication factor (previous delay * factor). Default is 1.6.
    /// </summary>
    /// <param name="backoffFactor">the backoff multiplication factor.</param>
    /// <returns>the builder to configure the exponential backoff.</returns>
    IExponentialBackoffBuilder BackoffFactor(double backoffFactor);

    /// <summary>
    /// Sets optional jitter factor (+/- factor of delay). Default is 0.1.
    /// </summary>
    /// <param name="jitterFactor">the jitter factor.</param>
    /// <returns>the builder to configure the exponential backoff.</returns>
    IExponentialBackoffBuilder JitterFactor(double jitterFactor);

    /// <summary>
    /// Sets the random source used to compute jitter. Default is new Random().
    /// </summary>
    /// <param name="random">the random number generator.</param>
    /// <returns>the builder to configure the exponential backoff.</returns>
    IExponentialBackoffBuilder Random(Random random);

    /// <summary>
    /// Builds the supplier with the provided configuration.
    /// </summary>
    /// <returns>the configured backoff supplier.</returns>
    IBackoffSupplier Build();
}
