using System;
using Game.Shared.Serialization;

namespace Game.Shared.Net.Messages
{
    /// <summary>KIEP_WAVE S→C: trạng thái một đợt Thiên Kiếp và các thẻ lựa chọn cho người chơi.</summary>
    public sealed class KiepWave : IMessage
    {
        public byte Wave;
        public long Hp;
        public long HpMax;
        public long DmgMin;
        public long DmgMax;
        public KiepDanger Danger;
        public KiepCardOffer[] Cards = Array.Empty<KiepCardOffer>();
        public int DeadlineMs;
        public string[] Effects = Array.Empty<string>();
        public byte TotalWaves;
        public byte Bolts;

        public void Write(IByteWriter writer)
        {
            writer.WriteByte(Wave);
            writer.WriteInt64(Hp);
            writer.WriteInt64(HpMax);
            writer.WriteInt64(DmgMin);
            writer.WriteInt64(DmgMax);
            writer.WriteByte((byte)Danger);

            int cardCount = Cards != null ? Cards.Length : 0;
            writer.WriteByte((byte)cardCount);
            for (int i = 0; i < cardCount; i++)
            {
                writer.WriteString(Cards[i].CardId);
                writer.WriteBool(Cards[i].Recommended);
            }

            writer.WriteInt32(DeadlineMs);

            int effectCount = Effects != null ? Effects.Length : 0;
            writer.WriteByte((byte)effectCount);
            for (int i = 0; i < effectCount; i++)
            {
                writer.WriteString(Effects[i]);
            }

            writer.WriteByte(TotalWaves);
            writer.WriteByte(Bolts);
        }

        public void Read(IByteReader reader)
        {
            Wave = reader.ReadByte();
            Hp = reader.ReadInt64();
            HpMax = reader.ReadInt64();
            DmgMin = reader.ReadInt64();
            DmgMax = reader.ReadInt64();
            Danger = (KiepDanger)reader.ReadByte();

            int cardCount = reader.ReadByte();
            Cards = cardCount == 0 ? Array.Empty<KiepCardOffer>() : new KiepCardOffer[cardCount];
            for (int i = 0; i < cardCount; i++)
            {
                Cards[i] = new KiepCardOffer
                {
                    CardId = reader.ReadString(),
                    Recommended = reader.ReadBool()
                };
            }

            DeadlineMs = reader.ReadInt32();

            int effectCount = reader.ReadByte();
            Effects = effectCount == 0 ? Array.Empty<string>() : new string[effectCount];
            for (int i = 0; i < effectCount; i++)
            {
                Effects[i] = reader.ReadString();
            }

            TotalWaves = reader.ReadByte();
            Bolts = reader.ReadByte();
        }
    }
}
