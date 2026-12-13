using Game.Shared.Net;
using Game.Shared.Serialization;

namespace Game.Client.Net
{
    /// <summary>Sự kiện từ luồng mạng; <see cref="Generation"/> để bỏ sự kiện của kết nối cũ.</summary>
    public readonly struct NetEvent
    {
        public NetEvent(NetEventKind kind, int generation, PacketHeader header, ByteBuffer body, string reason)
        {
            Kind = kind;
            Generation = generation;
            Header = header;
            Body = body;
            Reason = reason;
        }

        public NetEventKind Kind { get; }
        public int Generation { get; }
        public PacketHeader Header { get; }
        public ByteBuffer Body { get; }
        public string Reason { get; }
    }
}
