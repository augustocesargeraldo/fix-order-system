using OrderAccumulator.Services;
using QuickFix;
using QuickFix.Logger;
using QuickFix.Store;

namespace OrderAccumulator.Fix;

public class FixAcceptorHostedService(FixSessionManager sessionManager, OrderService orderService) : IHostedService
{
    private ThreadedSocketAcceptor? _acceptor;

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

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _acceptor?.Stop();
        return Task.CompletedTask;
    }
}
