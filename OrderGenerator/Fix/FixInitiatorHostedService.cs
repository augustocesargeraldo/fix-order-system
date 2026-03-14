using QuickFix;
using QuickFix.Logger;
using QuickFix.Store;
using QuickFix.Transport;

namespace OrderGenerator.Fix;

public class FixInitiatorHostedService(FixSessionManager sessionManager) : IHostedService
{
    private SocketInitiator? _initiator;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var settings = new SessionSettings("Fix/Initiator.cfg");

        var fixApp = new GeneratorFixApp(sessionManager);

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

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _initiator?.Stop();
        return Task.CompletedTask;
    }
}
