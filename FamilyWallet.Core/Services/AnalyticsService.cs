using FamilyWallet.Core.Models;

namespace FamilyWallet.Core.Services;

public class AnalyticsService
{
    private readonly List<TransactionModel> _transactions;

    public AnalyticsService(List<TransactionModel> transactions)
    {
        _transactions = transactions;
    }

    // Тестові набори даних:
    // 1. Декілька дохідних транзакцій у заданому часовому проміжку.
    // 2. Відсутність дохідних транзакцій у заданому проміжку.
    // 3. Наявність витратних транзакцій, які не повинні враховуватися.
    // 4. Дохідні транзакції до початкової дати.
    // 5. Дохідні транзакції після кінцевої дати.
    // 6. Транзакції безпосередньо на початковій та кінцевій датах.
    public decimal GetTotalIncome(DateTime startDate, DateTime endDate)
    {
        return _transactions
            .Where(t => t.IsIncome &&
                        t.Date >= startDate &&
                        t.Date < endDate)
            .Sum(t => t.Amount);
    }

    // Тестові набори даних:
    // 1. Декілька витратних транзакцій у заданому часовому проміжку.
    // 2. Відсутність витратних транзакцій у заданому проміжку.
    // 3. Наявність дохідних транзакцій, які не повинні враховуватися.
    // 4. Витратні транзакції до початкової дати.
    // 5. Витратні транзакції після кінцевої дати.
    // 6. Транзакції безпосередньо на початковій та кінцевій датах.
    public decimal GetTotalExpenses(DateTime startDate, DateTime endDate)
    {
        return _transactions
            .Where(t => !t.IsIncome &&
                        t.Date >= startDate &&
                        t.Date < endDate)
            .Sum(t => t.Amount);
    }

    // Тестові набори даних:
    // 1. Декілька витратних транзакцій однієї категорії.
    // 2. Витратні транзакції декількох різних категорій.
    // 3. Відсутність витратних транзакцій у заданому проміжку.
    // 4. Наявність дохідних транзакцій, які не повинні враховуватися.
    // 5. Транзакції за межами заданого часового проміжку.
    // 6. Декілька транзакцій однієї категорії для перевірки
    //    правильності підсумовування їхніх сум.
    public Dictionary<string, decimal> GetExpensesByCategory(
        DateTime startDate,
        DateTime endDate)
    {
        return _transactions
            .Where(t => !t.IsIncome &&
                        t.Date >= startDate &&
                        t.Date < endDate)
            .GroupBy(t => t.Category)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(t => t.Amount));
    }
}
