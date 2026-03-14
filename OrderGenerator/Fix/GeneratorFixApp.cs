using QuickFix;

namespace OrderGenerator.Fix;

public class GeneratorFixApp(FixSessionManager sessionManager) : MessageCracker, IApplication
{
    public void OnCreate(SessionID sessionID) { }

    public void OnLogon(SessionID sessionID)
    {
        sessionManager.SetSession(sessionID);
    }

    public void OnLogout(SessionID sessionID) { }

    public void ToAdmin(Message message, SessionID sessionID) { }

    public void ToApp(Message message, SessionID sessionId)
    {
        Console.WriteLine("Sending: " + message);
    }

    public void FromAdmin(Message message, SessionID sessionID) { }

    public void FromApp(Message message, SessionID sessionID)
    {
        Crack(message, sessionID);
    }
}
