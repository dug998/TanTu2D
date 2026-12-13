namespace Game.Client.Net
{
    /// <summary>Loại sự kiện luồng mạng đẩy sang luồng chính.</summary>
    public enum NetEventKind
    {
        Connected,
        Disconnected,
        Packet
    }
}
