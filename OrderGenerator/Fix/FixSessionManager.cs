using QuickFix;

namespace OrderGenerator.Fix;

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
            throw new Exception("FIX session not established");

        return _sessionId;
    }
}
