using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>MOVE_INPUT C→S: hướng 0–7 hoặc 255 = dừng (<see cref="MoveDir"/>). Gửi khi đổi hướng; server tính vị trí.</summary>
    public sealed class MoveInputReq : IMessage
    {
        public byte Dir;

        public void Write(IByteWriter writer)
        {
            writer.WriteByte(Dir);
        }

        public void Read(IByteReader reader)
        {
            Dir = reader.ReadByte();
        }
    }
}
