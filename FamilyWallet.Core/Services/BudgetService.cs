using FamilyWallet.Core.Models;

namespace FamilyWallet.Core.Services;

public class BudgetService
{
    private readonly FamilyWalletData _data;

    public BudgetService(FamilyWalletData data)
    {
        _data = data;
    }

    // Тестові набори даних:
    // 1. Нова категорія з коректним додатним лімітом.
    // 2. Категорія з пробілами на початку та в кінці.
    // 3. Порожня назва категорії.
    // 4. Назва категорії, що містить лише пробіли.
    // 5. Нульове значення максимального ліміту.
    // 6. Від'ємне значення максимального ліміту.
    // 7. Категорія, для якої ліміт уже існує.
    // 8. Існуюча категорія з відмінним регістром символів.
    // 9. Категорія з наявними витратами за поточний місяць.
    // 10. Категорія без транзакцій за поточний місяць.
    public BudgetLimitModel SetLimit(string category, decimal maxAmount)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Категорія не може бути порожньою.");

        if (maxAmount <= 0)
            throw new ArgumentException("Ліміт має бути більшим за нуль.");

        category = category.Trim();

        var existingLimit = _data.BudgetLimits.FirstOrDefault(
            x => string.Equals(
                x.CategoryId,
                category,
                StringComparison.OrdinalIgnoreCase));

        if (existingLimit != null)
        {
            existingLimit.MaxAmount = maxAmount;
            UpdateSpentAmount(existingLimit);
            return existingLimit;
        }

        var limit = new BudgetLimitModel
        {
            CategoryId = category,
            MaxAmount = maxAmount,
            CurrentAmount = GetSpentAmount(category)
        };

        _data.BudgetLimits.Add(limit);
        return limit;
    }

    // Тестові набори даних:
    // 1. Категорія з однією витратною транзакцією поточного місяця.
    // 2. Категорія з декількома витратними транзакціями.
    // 3. Категорія без транзакцій.
    // 4. Транзакції з однаковою назвою категорії,
    //    але різним регістром символів.
    // 5. Дохідні транзакції, які не повинні враховуватися.
    // 6. Транзакції за попередній місяць.
    // 7. Транзакції за наступний місяць.
    public decimal GetSpentAmount(string category)
    {
        var now = DateTime.Now;

        var startOfMonth = new DateTime(now.Year, now.Month, 1);
        var startOfNextMonth = startOfMonth.AddMonths(1);

        return _data.Transactions
            .Where(t =>
                !t.IsIncome &&
                t.Category.Equals(
                    category,
                    StringComparison.OrdinalIgnoreCase) &&
                t.Date >= startOfMonth &&
                t.Date < startOfNextMonth)
            .Sum(t => t.Amount);
    }

    // Тестові набори даних:
    // 1. Категорія, для якої фактичні витрати перевищують ліміт.
    // 2. Категорія, для якої фактичні витрати менші за ліміт.
    // 3. Категорія, для якої фактичні витрати дорівнюють ліміту.
    // 4. Категорія, для якої ліміт не встановлений.
    // 5. Категорія з витратами, що потребують оновлення
    //    поточного використаного ліміту.
    public bool IsLimitExceeded(string category)
    {
        var limit = _data.BudgetLimits.FirstOrDefault(b =>
            string.Equals(b.CategoryId, category,
                StringComparison.OrdinalIgnoreCase));

        if (limit == null)
            return false;

        UpdateSpentAmount(limit);
        return limit.CurrentAmount > limit.MaxAmount;
    }

    // Тестові набори даних:
    // 1. Список із декількома встановленими бюджетними лімітами.
    // 2. Список з одним бюджетним лімітом.
    // 3. Порожній список бюджетних лімітів.
    // 4. Ліміти з відповідними витратними транзакціями.
    // 5. Ліміти без відповідних транзакцій.
    // 6. Ліміти, для яких необхідно оновити поточну суму витрат.
    public IEnumerable<BudgetLimitModel> GetAllLimits()
    {
        foreach (var limit in _data.BudgetLimits)
            UpdateSpentAmount(limit);

        return _data.BudgetLimits.ToList();
    }

    // Тестові набори даних:
    // 1. Бюджетний ліміт із наявними витратами.
    // 2. Бюджетний ліміт без витратних транзакцій.
    // 3. Бюджетний ліміт із транзакціями різних категорій.
    // 4. Бюджетний ліміт із транзакціями за різні місяці.
    // Перевіряється опосередковано через SetLimit,
    // IsLimitExceeded та GetAllLimits.
    private void UpdateSpentAmount(BudgetLimitModel limit)
    {
        limit.CurrentAmount = GetSpentAmount(limit.CategoryId);
    }
}
