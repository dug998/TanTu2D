namespace Game.Shared.Text
{
    /// <summary>Một biến trong câu chữ: <c>{Name}</c> được thay bằng <see cref="Value"/> (GDD 21 §6).</summary>
    public readonly struct TextArg
    {
        public TextArg(string name, string value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; }
        public string Value { get; }
    }
}
