using OrderAccumulator.Services;
using QuickFix;
using QuickFix.Logger;
using QuickFix.Store;

namespace OrderAccumulator.Fix;

/// <summary>
/// Hosted service that starts the QuickFIX acceptor using settings file Fix/Acceptor.cfg.
/// </summary>
public class FixAcceptorHostedService(FixSessionManager sessionManager, OrderService orderService) : IHostedService
{
    private ThreadedSocketAcceptor? _acceptor;

    /// <summary>
    /// Starts the FIX acceptor.
    /// </summary>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        var settings = new SessionSettings("Fix/Acceptor.cfg");

        var fixApp = new AccumulatorFixApp(sessionManager, orderService);

        var storeFactory = new FileStoreFactory(settings);
        var logFactory = new FileLogFactory(settings);

        _acceptor = new ThreadedSocketAcceptor(
            fixApp,
            storeFactory,
            settings,
            logFactory);

        _acceptor.Start();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Stops the FIX acceptor.
    /// </summary>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _acceptor?.Stop();
        return Task.CompletedTask;
    }
}
