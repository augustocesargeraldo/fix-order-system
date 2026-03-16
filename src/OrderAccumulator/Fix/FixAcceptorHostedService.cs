using OrderAccumulator.Services;
using QuickFix;
using QuickFix.Logger;
using QuickFix.Store;

namespace OrderAccumulator.Fix;

/// <summary>
/// Hosted service responsible for starting the QuickFIX acceptor using the
/// configuration file Fix/Acceptor.cfg.
/// 
/// The acceptor represents the server side of the FIX connection and waits
/// for incoming FIX sessions from counterparties (initiators).
/// </summary>
public class FixAcceptorHostedService(FixSessionManager fixSessionManager, IExposureService exposureService) : IHostedService
{
    private ThreadedSocketAcceptor? _acceptor;

    /// <summary>
    /// Starts the FIX acceptor and begins listening for incoming FIX connections
    /// based on the configuration defined in Fix/Acceptor.cfg.
    /// </summary>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        var settings = new SessionSettings("Fix/Acceptor.cfg");

        var fixApp = new FixApplication(fixSessionManager, exposureService);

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
    /// Stops the FIX acceptor and closes all active FIX sessions.
    /// </summary>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _acceptor?.Stop();
        return Task.CompletedTask;
    }
}
