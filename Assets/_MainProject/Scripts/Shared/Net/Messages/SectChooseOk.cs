using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>SECT_CHOOSE_OK S→C: xác nhận chọn tông phái kèm bộ chiêu khởi đầu và linh lực.</summary>
    public sealed class SectChooseOk : IMessage
    {
        public string SectId;
        public SkillSlot[] Skills = Array.Empty<SkillSlot>();
        public long Mp;
        public long MpMax;

        public void Write(IByteWriter writer)
        {
            writer.WriteString(SectId);

            int skillCount = Skills != null ? Skills.Length : 0;
            writer.WriteInt16((short)skillCount);
            for (int i = 0; i < skillCount; i++)
            {
                writer.WriteString(Skills[i].SkillId);
                writer.WriteByte(Skills[i].Level);
                writer.WriteInt32(Skills[i].CdRemainMs);
            }

            writer.WriteInt64(Mp);
            writer.WriteInt64(MpMax);
        }

        public void Read(IByteReader reader)
        {
            SectId = reader.ReadString();

            int skillCount = reader.ReadInt16();
            Skills = skillCount <= 0 ? Array.Empty<SkillSlot>() : new SkillSlot[skillCount];
            for (int i = 0; i < skillCount; i++)
            {
                Skills[i] = new SkillSlot
                {
                    SkillId = reader.ReadString(),
                    Level = reader.ReadByte(),
                    CdRemainMs = reader.ReadInt32()
                };
            }

            Mp = reader.ReadInt64();
            MpMax = reader.ReadInt64();
        }
    }
}
