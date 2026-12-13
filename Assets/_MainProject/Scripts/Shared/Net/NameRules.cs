namespace Game.Shared.Net
{
    /// <summary>Luật tên nhân vật (file 00 mục 12, file 27 CHAR_CREATE): 2–12 ký tự, chữ (có dấu tiếng Việt) và số, không khoảng trắng.</summary>
    public static class NameRules
    {
        public const int MinLength = 2;
        public const int MaxLength = 12;

        public static bool IsValid(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length < MinLength || name.Length > MaxLength)
            {
                return false;
            }

            foreach (char c in name)
            {
                if (!char.IsLetterOrDigit(c))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
