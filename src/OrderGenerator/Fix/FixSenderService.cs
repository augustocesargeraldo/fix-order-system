using OrderGenerator.Requests;
using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderGenerator.Fix;

/// <summary>
/// Service responsible for sending FIX orders to the counterparty.
/// 
/// It builds a NewOrderSingle message and sends it through the active
/// FIX session managed by <see cref="FixSessionManager"/>.
/// </summary>
public class FixSenderService(FixSessionManager fixSessionManager) : IFixSenderService
{
    /// <summary>
    /// Sends a limit order to the FIX counterparty.
    /// </summary>
    /// <param name="symbol">Trading symbol (e.g. PETR4).</param>
    /// <param name="quantity">Order quantity.</param>
    /// <param name="price">Limit price.</param>
    /// <param name="side">Order side ("BUY" or "SELL").</param>
    public void SendOrder(string symbol, int quantity, decimal price, OrderSide side)
    {
        var sessionId = fixSessionManager.GetSession();

        var fixSide = side == OrderSide.Buy
            ? Side.BUY
            : Side.SELL;

        var order = new NewOrderSingle(
            new ClOrdID(Guid.NewGuid().ToString()),
            new Symbol(symbol.ToUpper()),
            new Side(fixSide),
            new TransactTime(DateTime.UtcNow),
            new OrdType(OrdType.LIMIT)
        );

        order.Set(new Symbol(symbol));
        order.Set(new OrderQty(quantity));
        order.Set(new Price(price));

        if (!Session.SendToTarget(order, sessionId))
            throw new InvalidOperationException("Failed to send FIX order.");
    }
}
