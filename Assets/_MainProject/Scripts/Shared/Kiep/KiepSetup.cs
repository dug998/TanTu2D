using System.Collections.Generic;

namespace Game.Shared.Kiep
{
    /// <summary>Thiết lập đầu vào cho một lần độ Thiên Kiếp.</summary>
    public sealed class KiepSetup
    {
        public KiepRow Row { get; set; }
        public IReadOnlyList<KiepCardRow> Cards { get; set; }
        public IReadOnlyDictionary<string, KiepEffectRow> Effects { get; set; }
        public long HpGoc { get; set; }
        public long Hp { get; set; }
        public long HpMax { get; set; }
        public int KhangLoiBp { get; set; }
        public int HoPhap { get; set; }
    }
}
