using QuickFix;
using QuickFix.Logger;
using QuickFix.Store;
using QuickFix.Transport;

namespace OrderGenerator.Fix;

/// <summary>
/// Hosted service responsible for starting the QuickFIX initiator using the
/// configuration file Fix/Initiator.cfg.
/// 
/// The initiator represents the client side of the FIX connection and is responsible
/// for establishing the session with the FIX acceptor (counterparty).
/// </summary>
public class FixInitiatorHostedService(FixSessionManager fixSessionManager, ILogger<FixApplication> logger) : IHostedService
{
    private SocketInitiator? _initiator;

    /// <summary>
    /// Starts the FIX initiator and establishes the FIX session based on the
    /// configuration defined in Fix/Initiator.cfg.
    /// </summary>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        var settings = new SessionSettings("Fix/Initiator.cfg");

        var fixApp = new FixApplication(fixSessionManager, logger);

        var storeFactory = new FileStoreFactory(settings);
        var logFactory = new FileLogFactory(settings);

        _initiator = new SocketInitiator(
            fixApp,
            storeFactory,
            settings,
            logFactory);

        _initiator.Start();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Stops the FIX initiator and closes the FIX session.
    /// </summary>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _initiator?.Stop();
        return Task.CompletedTask;
    }
}
