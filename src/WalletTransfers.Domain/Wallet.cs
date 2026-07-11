namespace WalletTransfers.Domain;

public sealed class Wallet
{
    private Wallet()
    {
        DocumentId = null!;
        Balance = null!;
    }

    private Wallet(DocumentId documentId, string name, Money balance)
    {
        DocumentId = documentId;
        Name = name;
        Balance = balance;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public int Id { get; private set; }
    public DocumentId DocumentId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Money Balance { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static Wallet Open(DocumentId documentId, string name, Money initialBalance)
    {
        var normalizedName = name?.Trim() ?? string.Empty;

        if (normalizedName.Length is < 2 or > 100)
        {
            throw new DomainException("Name must contain between 2 and 100 characters.");
        }

        return new Wallet(documentId, normalizedName, initialBalance);
    }

    public void Debit(Money amount)
    {
        Balance = Balance.Subtract(amount);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Credit(Money amount)
    {
        Balance = Balance.Add(amount);
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
