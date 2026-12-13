namespace Game.Client.Session
{
    /// <summary>Các bước từ mở game tới trong thế giới.</summary>
    public enum SessionPhase
    {
        Offline,
        Connecting,
        LoggingIn,
        CharSelect,
        Entering,
        InWorld,
        Reconnecting
    }
}
