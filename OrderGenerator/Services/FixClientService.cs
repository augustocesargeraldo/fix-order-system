using OrderGenerator.Fix;
using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderGenerator.Services;

public class FixClientService(FixSessionManager sessionManager) : IFixClientService
{
    public void SendOrder(string symbol, int quantity, decimal price, string side)
    {
        var sessionId = sessionManager.GetSession();

        var order = new NewOrderSingle(
            new ClOrdID(Guid.NewGuid().ToString()),
            new Symbol(symbol),
            new Side(side.Equals("BUY", StringComparison.CurrentCultureIgnoreCase) ? Side.BUY : Side.SELL),
            new TransactTime(DateTime.UtcNow),
            new OrdType(OrdType.LIMIT)
        );

        order.Set(new Symbol(symbol));
        order.Set(new OrderQty(quantity));
        order.Set(new Price(price));

        Session.SendToTarget(order, sessionId);
    }
}
