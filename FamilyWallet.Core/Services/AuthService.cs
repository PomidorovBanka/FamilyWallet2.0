using System;
using System.Security.Cryptography;
using FamilyWallet.Core.Interfaces;
using FamilyWallet.Core.Models;

namespace FamilyWallet.Core.Services;

public class AuthService : IAuthService
{
    private readonly FamilyWalletData _data;
    private UserModel? _currentUser;

    public AuthService(FamilyWalletData data)
    {
        _data = data;
    }

    // Тестові набори даних:
    // 1. Коректні ім'я користувача, електронна пошта та пароль.
    // 2. Ім'я користувача з пробілами на початку та в кінці.
    // 3. Порожнє ім'я користувача.
    // 4. Порожня електронна пошта.
    // 5. Порожній пароль.
    // 6. Поля, що містять лише пробіли.
    // 7. Електронна пошта, яка вже зареєстрована в системі.
    // 8. Електронна пошта з відмінним регістром символів,
    //    яка відповідає вже зареєстрованій адресі.
    public bool Register(
        string username,
        string email,
        string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
            return false;

        if (_data.Users.Any(u =>
            string.Equals(u.Email, email.Trim(),
                StringComparison.OrdinalIgnoreCase)))
            return false;

        var user = new UserModel
        {
            Username = username.Trim(),
            Email = email.Trim(),
            Role = "Member",
            PasswordHash = HashPassword(password)
        };

        _data.Users.Add(user);
            
        return true;
    }

    // Тестові набори даних:
    // 1. Правильна електронна пошта та відповідний пароль.
    // 2. Електронна пошта незареєстрованого користувача.
    // 3. Правильна електронна пошта та неправильний пароль.
    // 4. Правильна електронна пошта та порожній пароль.
    // 5. Електронна пошта з іншим регістром символів.
    // 6. Користувач із некоректним або пошкодженим хешем пароля.
    public bool Login(string email, string password)
    {
        var user = _data.Users.FirstOrDefault(u =>
            string.Equals(u.Email, email.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (user == null ||
            !VerifyPassword(password, user.PasswordHash))
            return false;

        _currentUser = user;
        return true;
    }

    // Тестові набори даних:
    // 1. Авторизований користувач, для якого необхідно завершити сеанс.
    // 2. Користувач, який повторно проходить авторизацію після виходу.
    // 3. Відсутність активної сесії користувача.
    public void Logout()
    {
        _currentUser = null;
    }

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32);

        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(
        string password, string storedHash)
    {
        string[] parts = storedHash.Split(':');

        if (parts.Length != 2)
            return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100_000,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(
                actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
