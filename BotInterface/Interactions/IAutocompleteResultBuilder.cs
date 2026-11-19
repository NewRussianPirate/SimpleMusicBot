namespace BotInterface.Interactions
{
    public interface IAutocompleteResultBuilder<TAutocompleteRes>
    {
        TAutocompleteRes Build(string name, string value);

        TAutocompleteRes Build(string name, short value);

        TAutocompleteRes Build(string name, ushort value);

        TAutocompleteRes Build(string name, int value);

        TAutocompleteRes Build(string name, uint value);

        TAutocompleteRes Build(string name, long value);

        TAutocompleteRes Build(string name, ulong value);

        TAutocompleteRes Build(string name, float value);

        TAutocompleteRes Build(string name, double value);

        TAutocompleteRes Build(string name, decimal value);
    }
}
