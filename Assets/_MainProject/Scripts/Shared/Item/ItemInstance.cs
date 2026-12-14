using System.Collections.Generic;

namespace Game.Shared.Item
{
    /// <summary>Một thể hiện vật phẩm cụ thể trong túi hoặc đang mặc trên nhân vật.</summary>
    public class ItemInstance
    {
        public long Uid { get; set; }
        public string ItemId { get; set; }
        public int Qty { get; set; }
        public ItemLocation Loc { get; set; }

        /// <summary>Vị trí ô trong túi (0..capacity-1); nếu đang mặc thì bằng chỉ số trong EquipSlots.</summary>
        public int Slot { get; set; }

        /// <summary>Cờ khóa giao dịch của bản sao này.</summary>
        public bool Locked { get; set; }

        /// <summary>Mã ô trang bị (VK, MU, ...); rỗng hoặc null với vật phẩm không phải trang bị.</summary>
        public string EqSlot { get; set; }

        public int Bac { get; set; }
        public int Pham { get; set; }

        /// <summary>Độ tinh trang bị (90–100).</summary>
        public int Quality { get; set; }

        /// <summary>Mức cường hóa hiện tại (0..16).</summary>
        public int Enhance { get; set; }

        /// <summary>Tích lũy tỉ lệ cường hóa ở mức hiện tại (bp, tối đa 2000).</summary>
        public int EnhanceAccumBp { get; set; }

        /// <summary>Danh sách dòng phụ (và dòng đặc biệt ở cuối với đồ Tiên).</summary>
        public List<SubStat> Subs { get; set; } = new List<SubStat>();

        /// <summary>True nếu thể hiện này là trang bị.</summary>
        public bool IsEquip => !string.IsNullOrEmpty(EqSlot);

        /// <summary>Tạo bản sao sâu độc lập của vật phẩm (bao gồm danh sách dòng phụ).</summary>
        public ItemInstance Clone()
        {
            var clonedSubs = new List<SubStat>(Subs != null ? Subs.Count : 0);
            if (Subs != null)
            {
                for (int i = 0; i < Subs.Count; i++)
                {
                    clonedSubs.Add(Subs[i]);
                }
            }

            return new ItemInstance
            {
                Uid = Uid,
                ItemId = ItemId,
                Qty = Qty,
                Loc = Loc,
                Slot = Slot,
                Locked = Locked,
                EqSlot = EqSlot,
                Bac = Bac,
                Pham = Pham,
                Quality = Quality,
                Enhance = Enhance,
                EnhanceAccumBp = EnhanceAccumBp,
                Subs = clonedSubs
            };
        }
    }
}
