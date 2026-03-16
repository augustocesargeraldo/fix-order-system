using OrderAccumulator.Services;
using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderAccumulator.Fix;

/// <summary>
/// FIX application implementation responsible for receiving NewOrderSingle
/// messages from the counterparty and updating internal exposures.
///
/// This application represents the accumulator side of the FIX session,
/// where orders are received, processed and execution reports are sent
/// back to the generator (counterparty).
/// </summary>
public class FixApplication(FixSessionManager fixSessionManager, IExposureService exposureService) : MessageCracker, IApplication
{
    /// <summary>
    /// Called when an application-level message is received from the counterparty.
    /// The message is cracked so the specific typed handler is invoked.
    /// </summary>
    public void FromApp(QuickFix.Message message, SessionID sessionId)
    {
        Crack(message, sessionId);
    }

    /// <summary>
    /// Handles incoming NewOrderSingle messages, updates internal exposures
    /// and sends execution reports back to the counterparty.
    /// </summary>
    public void OnMessage(NewOrderSingle message, SessionID sessionId)
    {
        var clOrdId = message.ClOrdID.Value;
        var symbol = message.Symbol.Value;
        var qty = message.OrderQty.Value;
        var price = message.Price.Value;
        var side = message.Side.Value;
        var isBuy = side == Side.BUY;        

        var orderId = Guid.NewGuid().ToString();

        SendNewExecutionReport(sessionId, orderId, clOrdId, symbol, side, qty, price);

        exposureService.UpdateExposure(symbol, qty, price, isBuy);

        SendTradeExecutionReport(sessionId, orderId, clOrdId, symbol, side, qty, price);
    }

    /// <summary>
    /// Sends an ExecutionReport with ExecType=NEW to acknowledge that the order
    /// has been accepted by the system.
    /// </summary>
    private static void SendNewExecutionReport(
        SessionID sessionId,
        string orderId,
        string clOrdId,
        string symbol,
        char side,
        decimal qty,
        decimal price)
    {
        var newReport = new ExecutionReport(
            new OrderID(orderId),
            new ExecID(Guid.NewGuid().ToString()),
            new ExecType(ExecType.NEW),
            new OrdStatus(OrdStatus.NEW),
            new Symbol(symbol),
            new Side(side),
            new LeavesQty(qty),
            new CumQty(0),
            new AvgPx(0)
        );

        newReport.SetField(new ClOrdID(clOrdId));
        newReport.SetField(new Price(price));
        newReport.SetField(new TransactTime(DateTime.Now));

        Session.SendToTarget(newReport, sessionId);
    }

    /// <summary>
    /// Sends an ExecutionReport with ExecType=TRADE to indicate that the order
    /// has been fully executed.
    /// </summary>
    private static void SendTradeExecutionReport(
        SessionID sessionId,
        string orderId,
        string clOrdId,
        string symbol,
        char side,
        decimal qty,
        decimal price)
    {
        var tradeReport = new ExecutionReport(
            new OrderID(orderId),
            new ExecID(Guid.NewGuid().ToString()),
            new ExecType(ExecType.TRADE),
            new OrdStatus(OrdStatus.FILLED),
            new Symbol(symbol),
            new Side(side),
            new LeavesQty(0),
            new CumQty(qty),
            new AvgPx(price)
        );
        tradeReport.SetField(new ClOrdID(clOrdId));
        tradeReport.SetField(new LastQty(qty));
        tradeReport.SetField(new LastPx(price));
        tradeReport.SetField(new OrderQty(qty));
        tradeReport.SetField(new TransactTime(DateTime.Now));

        Session.SendToTarget(tradeReport, sessionId);
    }

    public void OnCreate(SessionID sessionId) { }

    /// <summary>
    /// Called when a logon occurs. The session id is stored for later use.
    /// </summary>
    public void OnLogon(SessionID sessionId)
    {
        fixSessionManager.SetSession(sessionId);
    }

    public void OnLogout(SessionID sessionId) { }

    public void ToAdmin(QuickFix.Message message, SessionID sessionId) { }
    public void FromAdmin(QuickFix.Message message, SessionID sessionId) { }
    public void ToApp(QuickFix.Message message, SessionID sessionId) { }    
}
