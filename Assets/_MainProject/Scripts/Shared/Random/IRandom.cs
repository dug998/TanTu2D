namespace Game.Shared.Random
{
    /// <summary>Nguồn ngẫu nhiên inject vào server — seed được để test tất định.</summary>
    public interface IRandom
    {
        /// <summary>Số nguyên trong [minInclusive, maxExclusive).</summary>
        int NextInt(int minInclusive, int maxExclusive);

        /// <summary>Số thực trong [0, 1).</summary>
        float NextFloat();
    }
}
