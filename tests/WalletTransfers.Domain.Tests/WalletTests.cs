using WalletTransfers.Domain;

namespace WalletTransfers.Domain.Tests;

public sealed class WalletTests
{
    [Fact]
    public void Debit_ReducesBalance_WhenFundsAreAvailable()
    {
        var wallet = Wallet.Open(DocumentId.Create("12345678"), "Ada Lovelace", Money.Create(100));

        wallet.Debit(Money.Positive(35.50m));

        Assert.Equal(64.50m, wallet.Balance.Amount);
    }

    [Fact]
    public void Debit_Throws_WhenFundsAreInsufficient()
    {
        var wallet = Wallet.Open(DocumentId.Create("12345678"), "Ada Lovelace", Money.Create(10));

        var exception = Assert.Throws<DomainException>(() => wallet.Debit(Money.Positive(10.01m)));

        Assert.Equal("Insufficient balance.", exception.Message);
        Assert.Equal(10m, wallet.Balance.Amount);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("ABC12345")]
    public void Create_RejectsInvalidDocumentId(string value)
    {
        Assert.Throws<DomainException>(() => DocumentId.Create(value));
    }
}
