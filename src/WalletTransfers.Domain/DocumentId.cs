using System.Text.RegularExpressions;

namespace WalletTransfers.Domain;

public sealed record DocumentId
{
    private static readonly Regex Pattern = new("^[0-9]{6,12}$", RegexOptions.Compiled);

    public string Value { get; private init; } = string.Empty;

    private DocumentId()
    {
    }

    private DocumentId(string value)
    {
        Value = value;
    }

    public static DocumentId Create(string value)
    {
        var normalizedValue = value?.Trim() ?? string.Empty;

        if (!Pattern.IsMatch(normalizedValue))
        {
            throw new DomainException("Document ID must contain between 6 and 12 digits.");
        }

        return new DocumentId(normalizedValue);
    }

    public override string ToString() => Value;
}
