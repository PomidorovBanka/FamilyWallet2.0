using FamilyWallet.Core.Interfaces;
using FamilyWallet.Core.Models;

namespace FamilyWallet.Core.Services;

public class FamilyManagementService : IFamilyManagementService
{
    private readonly FamilyWalletData _data;

    public FamilyManagementService(FamilyWalletData data)
    {
        _data = data;
    }

    // Тестові набори даних:
    // 1. Коректна назва сімейної групи.
    // 2. Назва групи з пробілами на початку та в кінці.
    // 3. Порожня назва групи.
    // 4. Назва групи, що містить лише пробіли.
    // 5. Створення декількох сімейних груп.
    // 6. Створення групи з порожнім списком учасників.
    public void CreateFamilyGroup(string groupName)
    {
        if (string.IsNullOrWhiteSpace(groupName))
            throw new ArgumentException("Назва групи обов'язково.");
        _data.FamilyGroups.Add(new FamilyGroupModel
        {
            Name = groupName.Trim()
        });
    }

    // Тестові набори даних:
    // 1. Існуюча сімейна група та існуючий користувач.
    // 2. Додавання одного користувача до сімейної групи.
    // 3. Повторне додавання того самого користувача.
    // 4. Ідентифікатор неіснуючої сімейної групи.
    // 5. Ідентифікатор неіснуючого користувача.
    // 6. Сімейна група з декількома учасниками.
    // 7. Спроба додати користувача, який уже є учасником групи.
    public void AddMember(string familyId, string userId)
    {
        var family = _data.FamilyGroups.FirstOrDefault(
            f => f.Id == familyId);

        var user = _data.Users.FirstOrDefault(
            u => u.Id == userId);

        if (family == null)
            throw new ArgumentException("Сімейна група не знайдена.");

        if (user == null)
            throw new ArgumentException("Користувача не знайдено.");

        if (!family.MemberIds.Contains(userId))
            family.MemberIds.Add(userId);
    }

    // Тестові набори даних:
    // 1. Сімейна група з декількома зареєстрованими учасниками.
    // 2. Сімейна група з одним учасником.
    // 3. Сімейна група без учасників.
    // 4. Сімейна група, ідентифікатори учасників якої
    //    відповідають лише частині зареєстрованих користувачів.
    // 5. Ідентифікатор неіснуючої сімейної групи.
    // 6. Порожній список користувачів.
    // 7. Користувачі, які не входять до зазначеної сімейної групи.
    public IEnumerable<IUser> GetFamilyMembers(string familyId)
    {
        var family = _data.FamilyGroups.FirstOrDefault(
            f => f.Id == familyId);

        if (family == null)
            return Enumerable.Empty<IUser>();

        return _data.Users
            .Where(u => family.MemberIds.Contains(u.Id))
            .Cast<IUser>()
            .ToList();
    }
}
