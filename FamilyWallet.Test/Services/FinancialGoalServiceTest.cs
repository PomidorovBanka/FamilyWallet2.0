using FamilyWallet.Core.Models;
using FamilyWallet.Core.Services;
using Moq;
using FamilyWallet.Core.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FamilyWallet.Test.Services;

public class FinancialGoalServiceTest
{
    private static FinancialGoalService CreateService(
    FamilyWalletData? data = null,
    ITransactionService? transactionService = null)
    {
        var walletData = data ?? new FamilyWalletData();

        var txService = transactionService ??
                        new TransactionService(walletData);

        return new FinancialGoalService(walletData, txService);
    }

    [Fact]
    public void CreateGoal_ValidArguments_AddsGoalAndReturnsIt()
    {
        var data = new FamilyWalletData();
        var service = CreateService(data);
        var targetDate = new DateTime(2027, 12, 31);

        var goal = service.CreateGoal("  Emergency Fund  ", 10000m, targetDate);

        Assert.Equal("Emergency Fund", goal.Title);
        Assert.Equal(10000m, goal.TargetAmount);
        Assert.Equal(0m, goal.CurrentAmount);
        Assert.Equal(targetDate, goal.TargetDate);
        Assert.Single(data.FinancialGoals);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateGoal_InvalidTitle_ThrowsArgumentException(string title)
    {
        var service = CreateService();

        Assert.Throws<ArgumentException>(() =>
            service.CreateGoal(title, 1000m, DateTime.Today.AddMonths(6)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-250)]
    public void CreateGoal_InvalidTargetAmount_ThrowsArgumentOutOfRangeException(decimal targetAmount)
    {
        var service = CreateService();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.CreateGoal("Vacation", targetAmount, DateTime.Today.AddMonths(6)));
    }



    [Fact]
    public void AddSavings_ValidAmountAndExistingGoal_UpdatesAmountAndAddsTransaction_Moq()
    {
        var data = new FamilyWalletData();
        var mockTransactionService = new Mock<ITransactionService>();

        mockTransactionService
            .Setup(x => x.AddTransaction(
                "Фінансова ціль: Авто",
                1250m,
                false));

        var service = CreateService(data, mockTransactionService.Object);

        var goal = service.CreateGoal(
            "Авто",
            5000m,
            DateTime.Today.AddYears(1));

        service.AddSavings(goal.Id, 1250m);

        Assert.Equal(1250m, goal.CurrentAmount);

        mockTransactionService.Verify(
            x => x.AddTransaction(
                "Фінансова ціль: Авто",
                1250m,
                false),
            Times.Once);
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void AddSavings_InvalidAmount_ThrowsArgumentOutOfRangeException_Moq(
    decimal amount)
    {
        var mockTransactionService = new Mock<ITransactionService>();
        var service = CreateService(
            transactionService: mockTransactionService.Object);

        var goal = service.CreateGoal(
            "Авто",
            5000m,
            DateTime.Today.AddYears(1));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.AddSavings(goal.Id, amount));

        mockTransactionService.Verify(
            x => x.AddTransaction(
                It.IsAny<string>(),
                It.IsAny<decimal>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public void AddSavings_GoalNotFound_ThrowsArgumentException_Moq()
    {
        var mockTransactionService = new Mock<ITransactionService>();

        var service = CreateService(
            transactionService: mockTransactionService.Object);

        Assert.Throws<ArgumentException>(
            () => service.AddSavings("missing-id", 100m));

        mockTransactionService.Verify(
            x => x.AddTransaction(
                It.IsAny<string>(),
                It.IsAny<decimal>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public void GetAllGoals_ReturnsAllExistingGoals()
    {
        var data = new FamilyWalletData
        {
            FinancialGoals =
            {
                new FinancialGoalModel { Title = "Goal 1", TargetAmount = 1000m },
                new FinancialGoalModel { Title = "Goal 2", TargetAmount = 2000m }
            }
        };
        var service = CreateService(data);

        var goals = service.GetAllGoals().ToList();

        Assert.Equal(2, goals.Count);
    }

    [Fact]
    public void GetProgressPercent_ExistingGoal_ReturnsCorrectPercentage()
    {
        var data = new FamilyWalletData();
        var service = CreateService(data);
        var goal = service.CreateGoal("Laptop", 2000m, DateTime.Today.AddMonths(3));
        service.AddSavings(goal.Id, 500m);

        var progress = service.GetProgressPercent(goal.Id);

        Assert.Equal(25m, progress);
    }

    [Fact]
    public void GetProgressPercent_ExceedsTarget_CappedAt100Percent()
    {
        var data = new FamilyWalletData();
        var service = CreateService(data);
        var goal = service.CreateGoal("Laptop", 1000m, DateTime.Today.AddMonths(3));
        service.AddSavings(goal.Id, 1500m);

        var progress = service.GetProgressPercent(goal.Id);

        Assert.Equal(100m, progress);
    }

    [Fact]
    public void GetProgressPercent_GoalNotFound_ThrowsArgumentException()
    {
        var service = CreateService();

        Assert.Throws<ArgumentException>(() => service.GetProgressPercent("missing-id"));
    }
}