using FamilyWallet.Core.Interfaces;
using FamilyWallet.Core.Models;
using Moq;
using Xunit;

namespace FamilyWallet.Tests;

// Класс-прототип, использующий зависимость через интерфейс для мокирования
public class TransactionProcessorPrototype
{
    private readonly ITransactionService _transactionService;

    public TransactionProcessorPrototype(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public decimal RegisterAndGetBalance(TransactionModel transaction)
    {
        _transactionService.AddTransaction(
            transaction.Category,
            transaction.Amount,
            transaction.IsIncome);

        return _transactionService.GetTotalBalance();
    }
}

public class TransactionServiceMockTests
{
    [Fact]
    public void RegisterAndGetBalance_CallsAddTransactionAndReturnsExpectedBalance()
    {
        // Arrange: создаём мок сервиса транзакций
        var mockService = new Mock<ITransactionService>();
        mockService.Setup(s => s.GetTotalBalance()).Returns(1500.50m);

        var prototype = new TransactionProcessorPrototype(mockService.Object);
        var tx = new TransactionModel
        {
            Category = "Groceries",
            Amount = 250.50m,
            IsIncome = false
        };

        // Act
        var balance = prototype.RegisterAndGetBalance(tx);

        // Assert
        Assert.Equal(1500.50m, balance);
        mockService.Verify(
            s => s.AddTransaction("Groceries", 250.50m, false),
         Times.Once());
        mockService.Verify(s => s.GetTotalBalance(), Times.Once());
    }
}