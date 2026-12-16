using FamilyWallet.Core.Validators;

namespace FamilyWallet.Test.Services;

public class ValidatorServiceTest
{
    private readonly ValidationService _validator = new();

    [Theory]
    [InlineData("alice")]
    [InlineData("user_123")]
    [InlineData("Олена")]
    public void IsValidUsername_ValidUsernames_ReturnsTrue(string username)
    {
        Assert.True(_validator.IsValidUsername(username));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void IsValidUsername_InvalidUsernames_ReturnsFalse(string username)
    {
        Assert.False(_validator.IsValidUsername(username));
    }

    [Theory]
    [InlineData("user@example.com")]
    [InlineData("first.last@domain.org")]
    public void IsValidEmail_ValidEmails_ReturnsTrue(string email)
    {
        Assert.True(_validator.IsValidEmail(email));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid-email")]
    [InlineData("user@domain")]
    [InlineData("user @example.com")]
    public void IsValidEmail_InvalidEmails_ReturnsFalse(string email)
    {
        Assert.False(_validator.IsValidEmail(email));
    }

    [Theory]
    [InlineData("Password1")]
    [InlineData("Пароль123")]
    [InlineData("StrongPass99!")]
    public void IsValidPassword_ValidPasswords_ReturnsTrue(string password)
    {
        Assert.True(_validator.IsValidPassword(password));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Pass1")]          // too short (< 8)
    [InlineData("password1")]      // missing uppercase letter
    [InlineData("PasswordOnly")]   // missing digit
    public void IsValidPassword_InvalidPasswords_ReturnsFalse(string password)
    {
        Assert.False(_validator.IsValidPassword(password));
    }
}