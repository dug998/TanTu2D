using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>PHACHUONG_DO C→S: use_ngungkhi (file 27).</summary>
    public sealed class PhaChuongDoReq : IMessage
    {
        public bool UseNgungKhi;

        public void Write(IByteWriter writer) => writer.WriteBool(UseNgungKhi);

        public void Read(IByteReader reader) => UseNgungKhi = reader.ReadBool();
    }
}
