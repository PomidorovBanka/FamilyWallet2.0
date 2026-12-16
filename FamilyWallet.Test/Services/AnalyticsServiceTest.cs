using FamilyWallet.Core.Models;
using FamilyWallet.Core.Services;

namespace FamilyWallet.Test.Services;

public class AnalyticsServiceTest
{
    [Fact]
    public void GetTotalIncome_TransactionsWithinDateRange_ReturnsCorrectSum()
    {
        var startDate = new DateTime(2026, 5, 1);
        var endDate = new DateTime(2026, 5, 31);
        var transactions = new List<TransactionModel>
        {
            new() { Category = "Salary", Amount = 1500m, IsIncome = true, Date = new DateTime(2026, 5, 1) },
            new() { Category = "Bonus", Amount = 500m, IsIncome = true, Date = new DateTime(2026, 5, 15) },
            new() { Category = "Groceries", Amount = 200m, IsIncome = false, Date = new DateTime(2026, 5, 10) },
            new() { Category = "Salary", Amount = 1500m, IsIncome = true, Date = new DateTime(2026, 4, 30) },
            new() { Category = "Salary", Amount = 1500m, IsIncome = true, Date = endDate } // endDate is exclusive
        };
        var service = new AnalyticsService(transactions);

        var result = service.GetTotalIncome(startDate, endDate);

        Assert.Equal(2000m, result);
    }

    [Fact]
    public void GetTotalIncome_NoTransactionsInRange_ReturnsZero()
    {
        var transactions = new List<TransactionModel>
        {
            new() { Category = "Salary", Amount = 1500m, IsIncome = true, Date = new DateTime(2026, 1, 10) }
        };
        var service = new AnalyticsService(transactions);

        var result = service.GetTotalIncome(new DateTime(2026, 5, 1), new DateTime(2026, 5, 31));

        Assert.Equal(0m, result);
    }

    [Fact]
    public void GetTotalExpenses_TransactionsWithinDateRange_ReturnsCorrectSum()
    {
        var startDate = new DateTime(2026, 5, 1);
        var endDate = new DateTime(2026, 5, 31);
        var transactions = new List<TransactionModel>
        {
            new() { Category = "Food", Amount = 120.50m, IsIncome = false, Date = new DateTime(2026, 5, 5) },
            new() { Category = "Utilities", Amount = 80m, IsIncome = false, Date = new DateTime(2026, 5, 20) },
            new() { Category = "Salary", Amount = 2000m, IsIncome = true, Date = new DateTime(2026, 5, 10) },
            new() { Category = "Food", Amount = 50m, IsIncome = false, Date = new DateTime(2026, 6, 1) }
        };
        var service = new AnalyticsService(transactions);

        var result = service.GetTotalExpenses(startDate, endDate);

        Assert.Equal(200.50m, result);
    }

    [Fact]
    public void GetTotalExpenses_NoTransactionsInRange_ReturnsZero()
    {
        var transactions = new List<TransactionModel>
        {
            new() { Category = "Food", Amount = 100m, IsIncome = false, Date = new DateTime(2026, 3, 15) }
        };
        var service = new AnalyticsService(transactions);

        var result = service.GetTotalExpenses(new DateTime(2026, 5, 1), new DateTime(2026, 5, 31));

        Assert.Equal(0m, result);
    }

    [Fact]
    public void GetExpensesByCategory_TransactionsWithinDateRange_ReturnsCorrectGroupedSums()
    {
        var startDate = new DateTime(2026, 5, 1);
        var endDate = new DateTime(2026, 5, 31);
        var transactions = new List<TransactionModel>
        {
            new() { Category = "Food", Amount = 100m, IsIncome = false, Date = new DateTime(2026, 5, 2) },
            new() { Category = "Food", Amount = 50m, IsIncome = false, Date = new DateTime(2026, 5, 12) },
            new() { Category = "Transport", Amount = 40m, IsIncome = false, Date = new DateTime(2026, 5, 18) },
            new() { Category = "Salary", Amount = 3000m, IsIncome = true, Date = new DateTime(2026, 5, 1) },
            new() { Category = "Transport", Amount = 99m, IsIncome = false, Date = new DateTime(2026, 4, 1) }
        };
        var service = new AnalyticsService(transactions);

        var result = service.GetExpensesByCategory(startDate, endDate);

        Assert.Equal(2, result.Count);
        Assert.Equal(150m, result["Food"]);
        Assert.Equal(40m, result["Transport"]);
    }

    [Fact]
    public void GetExpensesByCategory_NoTransactionsInRange_ReturnsEmptyDictionary()
    {
        var transactions = new List<TransactionModel>
        {
            new() { Category = "Salary", Amount = 2000m, IsIncome = true, Date = new DateTime(2026, 5, 10) }
        };
        var service = new AnalyticsService(transactions);

        var result = service.GetExpensesByCategory(new DateTime(2026, 5, 1), new DateTime(2026, 5, 31));

        Assert.Empty(result);
    }
}