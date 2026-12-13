namespace Game.Server.Net
{
    /// <summary>Giai đoạn của một phiên: phải đi đúng thứ tự HELLO → LOGIN → CHAR_ENTER.</summary>
    public enum SessionState
    {
        Connected,
        Greeted,
        LoggedIn,
        Entering,
        InWorld,
        Closed
    }
}
