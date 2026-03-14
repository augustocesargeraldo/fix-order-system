using OrderAccumulator.Services;
using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderAccumulator.Fix;

/// <summary>
/// FIX application implementation that receives NewOrderSingle messages
/// and forwards them to the OrderService to update exposures.
/// </summary>
public class AccumulatorFixApp(FixSessionManager sessionManager, OrderService orderService) : MessageCracker, IApplication
{
    /// <summary>
    /// Called when an application-level message is received from the counterparty.
    /// The message is cracked so the specific typed handler is invoked.
    /// </summary>
    public void FromApp(QuickFix.Message message, SessionID sessionID)
    {
        Crack(message, sessionID);
    }

    /// <summary>
    /// Handles incoming NewOrderSingle messages and updates internal exposures.
    /// </summary>
    public void OnMessage(NewOrderSingle message, SessionID sessionID)
    {
        var symbol = message.Symbol.Value;
        var qty = message.OrderQty.Value;
        var price = message.Price.Value;
        var side = message.Side.Value;
        var isBuy = side == Side.BUY;

        orderService.AddOrder(symbol, qty, price, isBuy);

        // ExecutionReport sending is intentionally commented out here.
        // It can be enabled if ACK/exec reports back to the sender are required.

        //var execReport = new ExecutionReport(
        //    new OrderID(Guid.NewGuid().ToString()),
        //    new ExecID(Guid.NewGuid().ToString()),
        //    new ExecType(ExecType.NEW),
        //    new OrdStatus(OrdStatus.NEW),
        //    new Symbol(symbol),
        //    new Side(side),
        //    new LeavesQty(qty),
        //    new CumQty(0),
        //    new AvgPx(0)
        //);

        //var sessionId = sessionManager.GetSession();
        //Session.SendToTarget(execReport, sessionId);
    }

    /// <summary>
    /// Called when a session is created.
    /// </summary>
    public void OnCreate(SessionID sessionId) { }

    /// <summary>
    /// Called when a logon occurs. The session id is stored for later use.
    /// </summary>
    public void OnLogon(SessionID sessionID)
    {
        sessionManager.SetSession(sessionID);
    }

    /// <summary>
    /// Called when a logout occurs.
    /// </summary>
    public void OnLogout(SessionID sessionId) { }

    public void ToAdmin(QuickFix.Message message, SessionID sessionId) { }
    public void FromAdmin(QuickFix.Message message, SessionID sessionId) { }
    public void ToApp(QuickFix.Message message, SessionID sessionId) { }
}
