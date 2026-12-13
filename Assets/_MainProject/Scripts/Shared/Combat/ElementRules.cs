namespace Game.Shared.Combat
{
    /// <summary>Quy tắc ngũ hành tương khắc (vòng Kim → Mộc → Thổ → Thủy → Hỏa → Kim).</summary>
    public static class ElementRules
    {
        /// <summary>Số lượng hệ ngũ hành (không tính None).</summary>
        public const int ElementCount = 5;

        /// <summary>Hệ số trung tính (100%).</summary>
        public const int NeutralBp = 10000;

        /// <summary>Hệ số khắc hệ trong PvE (+25%).</summary>
        public const int PveCounterBp = 12500;

        /// <summary>Hệ số bị khắc trong PvE (-25%).</summary>
        public const int PveCounteredBp = 7500;

        /// <summary>Hệ số khắc hệ trong PvP (v10.1: +10%).</summary>
        public const int PvpCounterBp = 11000;

        /// <summary>Hệ số bị khắc trong PvP (v10.1: -10%).</summary>
        public const int PvpCounteredBp = 9000;

        /// <summary>Chuyển mã chuỗi hệ (trong sect.csv) sang Element; rỗng hoặc không hợp lệ trả None.</summary>
        public static Element Parse(string he)
        {
            if (string.IsNullOrWhiteSpace(he))
            {
                return Element.None;
            }

            switch (he.Trim().ToUpperInvariant())
            {
                case "KIM":
                    return Element.Kim;
                case "MOC":
                    return Element.Moc;
                case "THO":
                    return Element.Tho;
                case "THUY":
                    return Element.Thuy;
                case "HOA":
                    return Element.Hoa;
                default:
                    return Element.None;
            }
        }

        /// <summary>Kiểm tra hệ a có khắc hệ b hay không (Kim → Mộc → Thổ → Thủy → Hỏa → Kim).</summary>
        public static bool Counters(Element a, Element b)
        {
            return (a == Element.Kim && b == Element.Moc)
                || (a == Element.Moc && b == Element.Tho)
                || (a == Element.Tho && b == Element.Thuy)
                || (a == Element.Thuy && b == Element.Hoa)
                || (a == Element.Hoa && b == Element.Kim);
        }

        /// <summary>Trả hệ số tương khắc theo đơn vị 1/100% (bp); nếu một trong hai phía là None thì trả 10000.</summary>
        public static int RelationBp(Element atk, Element def, bool pvp)
        {
            if (atk == Element.None || def == Element.None)
            {
                return NeutralBp;
            }

            if (Counters(atk, def))
            {
                return pvp ? PvpCounterBp : PveCounterBp;
            }

            if (Counters(def, atk))
            {
                return pvp ? PvpCounteredBp : PveCounteredBp;
            }

            return NeutralBp;
        }
    }
}
