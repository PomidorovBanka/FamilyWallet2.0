using FamilyWallet.Core.Models;
using FamilyWallet.Core.Services;

namespace FamilyWallet.Test.Services;

public class BudgetServiceTest
{
    [Fact]
    public void SetLimit_ValidCategoryAndAmount_AddsNewLimit()
    {
        var data = new FamilyWalletData
        {
            Transactions =
            {
                new TransactionModel
                {
                    Category = "Food",
                    Amount = 120m,
                    IsIncome = false,
                    Date = DateTime.Now
                }
            }
        };
        var service = new BudgetService(data);

        var limit = service.SetLimit("  Food  ", 500m);

        Assert.Equal("Food", limit.CategoryId);
        Assert.Equal(500m, limit.MaxAmount);
        Assert.Equal(120m, limit.CurrentAmount);
        Assert.Single(data.BudgetLimits);
    }

    [Fact]
    public void SetLimit_ExistingCategory_UpdatesExistingLimit()
    {
        var data = new FamilyWalletData
        {
            BudgetLimits =
            {
                new BudgetLimitModel { Id = "lim1", CategoryId = "Food", MaxAmount = 300m }
            },
            Transactions =
            {
                new TransactionModel { Category = "food", Amount = 150m, IsIncome = false, Date = DateTime.Now }
            }
        };
        var service = new BudgetService(data);

        var updated = service.SetLimit("FOOD", 600m);

        Assert.Single(data.BudgetLimits);
        Assert.Equal("lim1", updated.Id);
        Assert.Equal(600m, updated.MaxAmount);
        Assert.Equal(150m, updated.CurrentAmount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetLimit_InvalidCategory_ThrowsArgumentException(string category)
    {
        var service = new BudgetService(new FamilyWalletData());

        Assert.Throws<ArgumentException>(() => service.SetLimit(category, 200m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void SetLimit_InvalidMaxAmount_ThrowsArgumentException(decimal maxAmount)
    {
        var service = new BudgetService(new FamilyWalletData());

        Assert.Throws<ArgumentException>(() => service.SetLimit("Food", maxAmount));
    }

    [Fact]
    public void GetSpentAmount_CategoryWithTransactions_ReturnsCorrectSumForCurrentMonth()
    {
        var now = DateTime.Now;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);
        var data = new FamilyWalletData
        {
            Transactions =
            {
                new TransactionModel { Category = "Food", Amount = 75m, IsIncome = false, Date = startOfMonth },
                new TransactionModel { Category = "FOOD", Amount = 25m, IsIncome = false, Date = now },
                new TransactionModel { Category = "Food", Amount = 500m, IsIncome = true, Date = now }, // income ignored
                new TransactionModel { Category = "Food", Amount = 200m, IsIncome = false, Date = startOfMonth.AddDays(-1) } // previous month ignored
            }
        };
        var service = new BudgetService(data);

        var spent = service.GetSpentAmount("Food");

        Assert.Equal(100m, spent);
    }

    [Fact]
    public void GetSpentAmount_CategoryWithoutTransactions_ReturnsZero()
    {
        var service = new BudgetService(new FamilyWalletData());

        var spent = service.GetSpentAmount("Entertainment");

        Assert.Equal(0m, spent);
    }

    [Fact]
    public void IsLimitExceeded_LimitExceeded_ReturnsTrue()
    {
        var data = new FamilyWalletData
        {
            BudgetLimits =
            {
                new BudgetLimitModel { CategoryId = "Food", MaxAmount = 100m }
            },
            Transactions =
            {
                new TransactionModel { Category = "Food", Amount = 101m, IsIncome = false, Date = DateTime.Now }
            }
        };
        var service = new BudgetService(data);

        Assert.True(service.IsLimitExceeded("Food"));
    }

    [Fact]
    public void IsLimitExceeded_LimitNotExceeded_ReturnsFalse()
    {
        var data = new FamilyWalletData
        {
            BudgetLimits =
            {
                new BudgetLimitModel { CategoryId = "Food", MaxAmount = 200m }
            },
            Transactions =
            {
                new TransactionModel { Category = "Food", Amount = 200m, IsIncome = false, Date = DateTime.Now }
            }
        };
        var service = new BudgetService(data);

        Assert.False(service.IsLimitExceeded("Food"));
    }

    [Fact]
    public void IsLimitExceeded_LimitNotFound_ReturnsFalse()
    {
        var service = new BudgetService(new FamilyWalletData());

        Assert.False(service.IsLimitExceeded("UnknownCategory"));
    }

    [Fact]
    public void GetAllLimits_UpdatesSpentAmountsAndReturnsAllLimits()
    {
        var data = new FamilyWalletData
        {
            BudgetLimits =
            {
                new BudgetLimitModel { CategoryId = "Food", MaxAmount = 500m },
                new BudgetLimitModel { CategoryId = "Bills", MaxAmount = 300m }
            },
            Transactions =
            {
                new TransactionModel { Category = "Food", Amount = 120m, IsIncome = false, Date = DateTime.Now },
                new TransactionModel { Category = "Bills", Amount = 90m, IsIncome = false, Date = DateTime.Now }
            }
        };
        var service = new BudgetService(data);

        var limits = service.GetAllLimits().ToList();

        Assert.Equal(2, limits.Count);
        Assert.Equal(120m, limits.First(l => l.CategoryId == "Food").CurrentAmount);
        Assert.Equal(90m, limits.First(l => l.CategoryId == "Bills").CurrentAmount);
    }
}