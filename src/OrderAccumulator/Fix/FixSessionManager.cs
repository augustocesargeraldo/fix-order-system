using QuickFix;

namespace OrderAccumulator.Fix;

/// <summary>
/// Stores the current FIX SessionID after logon so it can be reused
/// by other components when sending messages to the counterparty.
/// </summary>
public class FixSessionManager
{
    private SessionID? _sessionId;

    public void SetSession(SessionID sessionId)
    {
        _sessionId = sessionId;
    }

    public SessionID GetSession()
    {
        if (_sessionId == null)
            throw new InvalidOperationException("FIX session not established");

        return _sessionId;
    }
}
