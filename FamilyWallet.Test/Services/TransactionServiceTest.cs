using FamilyWallet.Core.Services;

namespace FamilyWallet.Test.Services;

public class TransactionServiceTest
{
    [Fact]
    public void AddTransaction_ValidArguments_AddsTransactionToList()
    {
        var data = new FamilyWalletData();
        var service = new TransactionService(data);

        service.AddTransaction("  Salary  ", 2500m, isIncome: true);

        var tx = Assert.Single(service.Transactions);
        Assert.Equal("Salary", tx.Category);
        Assert.Equal(2500m, tx.Amount);
        Assert.True(tx.IsIncome);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddTransaction_InvalidCategory_ThrowsArgumentException(string? category)
    {
        var service = new TransactionService(new FamilyWalletData());

        Assert.Throws<ArgumentException>(() => service.AddTransaction(category!, 100m, true));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void AddTransaction_InvalidAmount_ThrowsArgumentException(decimal amount)
    {
        var service = new TransactionService(new FamilyWalletData());

        Assert.Throws<ArgumentException>(() => service.AddTransaction("Food", amount, false));
    }

    [Fact]
    public void GetTotalBalance_EmptyTransactions_ReturnsZero()
    {
        var service = new TransactionService(new FamilyWalletData());

        Assert.Equal(0m, service.GetTotalBalance());
    }

    [Fact]
    public void GetTotalBalance_MixedTransactions_ReturnsCorrectBalance()
    {
        var service = new TransactionService(new FamilyWalletData());
        service.AddTransaction("Salary", 1000m, isIncome: true);
        service.AddTransaction("Groceries", 250m, isIncome: false);
        service.AddTransaction("Bonus", 150m, isIncome: true);

        Assert.Equal(900m, service.GetTotalBalance());
    }

    [Fact]
    public void Transactions_ReturnsReadOnlyListOfTransactions()
    {
        var service = new TransactionService(new FamilyWalletData());
        service.AddTransaction("Coffee", 10m, isIncome: false);

        var readOnlyList = Assert.IsAssignableFrom<IReadOnlyList<FamilyWallet.Core.Models.TransactionModel>>(service.Transactions);
        Assert.Single(readOnlyList);
    }
}