using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    public sealed class NpcTalkOk : IMessage
    {
        public string NpcId;
        public string Line;
        public NpcQuestOption[] Quests;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(NpcId);
            writer.WriteString(Line);
            int count = Quests?.Length ?? 0;
            writer.WriteUInt16(checked((ushort)count));
            for (int i = 0; i < count; i++)
            {
                Quests[i].Write(writer);
            }
        }

        public void Read(IByteReader reader)
        {
            NpcId = reader.ReadString();
            Line = reader.ReadString();
            Quests = new NpcQuestOption[reader.ReadUInt16()];
            for (int i = 0; i < Quests.Length; i++)
            {
                Quests[i] = new NpcQuestOption();
                Quests[i].Read(reader);
            }
        }
    }
}
