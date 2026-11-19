namespace BotInterface.Interactions
{
    public readonly struct AutocompleteResult
    {
        public readonly string Name;

        public readonly object Value;

        public AutocompleteResult(string name, object value)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentNullException(nameof(name));
            Name = name;
            Value = value ?? throw new ArgumentNullException(nameof(value));
        }
    }
}
