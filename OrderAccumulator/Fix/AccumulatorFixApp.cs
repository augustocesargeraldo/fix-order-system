using OrderAccumulator.Services;
using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderAccumulator.Fix;

public class AccumulatorFixApp(FixSessionManager sessionManager, OrderService orderService) : MessageCracker, IApplication
{
    public void FromApp(QuickFix.Message message, SessionID sessionID)
    {
        Crack(message, sessionID);
    }

    public void OnMessage(NewOrderSingle message, SessionID sessionID)
    {
        var symbol = message.Symbol.Value;
        var qty = message.OrderQty.Value;
        var price = message.Price.Value;
        var side = message.Side.Value;
        var isBuy = side == Side.BUY;

        orderService.AddOrder(symbol, qty, price, isBuy);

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

    public void OnCreate(SessionID sessionId) { }

    public void OnLogon(SessionID sessionID)
    {
        sessionManager.SetSession(sessionID);
    }

    public void OnLogout(SessionID sessionId) { }

    public void ToAdmin(QuickFix.Message message, SessionID sessionId) { }

    public void FromAdmin(QuickFix.Message message, SessionID sessionId) { }

    public void ToApp(QuickFix.Message message, SessionID sessionId) { }
}
