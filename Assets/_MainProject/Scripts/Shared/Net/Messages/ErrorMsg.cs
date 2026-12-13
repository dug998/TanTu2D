using System.Collections.Generic;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>ERROR S→C: request_seq, code (error_code.csv), args.</summary>
    public sealed class ErrorMsg : IMessage
    {
        public int RequestSeq;
        public string Code;
        public Dictionary<string, string> Args = new Dictionary<string, string>();

        public void Write(IByteWriter writer)
        {
            writer.WriteInt32(RequestSeq);
            writer.WriteString(Code);
            MessageIo.WriteStringMap(writer, Args);
        }

        public void Read(IByteReader reader)
        {
            RequestSeq = reader.ReadInt32();
            Code = reader.ReadString();
            Args = MessageIo.ReadStringMap(reader);
        }
    }
}
