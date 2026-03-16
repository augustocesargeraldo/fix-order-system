using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderGenerator.Fix;

/// <summary>
/// FIX application implementation responsible for receiving ExecutionReport
/// messages from the counterparty and logging order lifecycle events.
///
/// This application represents the generator side of the FIX session,
/// where orders are sent and execution updates are received from the
/// accumulator (counterparty).
/// </summary>
public class FixApplication(FixSessionManager fixSessionManager, ILogger<FixApplication> logger) : MessageCracker, IApplication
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
    /// Handles incoming ExecutionReport messages and logs order state changes
    /// such as order acceptance (NEW) and trade executions (TRADE).
    /// </summary>
    public void OnMessage(ExecutionReport report, SessionID sessionId)
    {
        var time = report.TransactTime;

        var clOrdId = report.ClOrdID.Value;
        var symbol = report.Symbol.Value;
        var side = report.Side.Value == Side.BUY ? "B" : "S";
        var execType = report.ExecType.Value;

        if (execType == ExecType.NEW)
        {
            var qty = report.LeavesQty.Value;
            decimal price = report.IsSetPrice() ? report.Price.Value : 0;

            logger.LogInformation(
                "{Time} {ClOrdId} NEW   {Symbol} {Side} {Qty} @ {Price}",
                time, clOrdId, symbol, side, qty, price
            );
        }
        else if (execType == ExecType.TRADE)
        {
            var qty = report.LastQty.Value;
            var price = report.LastPx.Value;

            logger.LogInformation(
                "{Time} {ClOrdId} TRADE {Symbol} {Side} {Qty} @ {Price}",
                time, clOrdId, symbol, side, qty, price
            );
        }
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
