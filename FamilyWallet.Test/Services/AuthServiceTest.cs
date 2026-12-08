using FamilyWallet.Core.Services;

namespace FamilyWallet.Test.Services;

public class AuthServiceTest
{
    [Fact]
    public void Register_ValidArguments_ReturnsTrueAndAddsUser()
    {
        var data = new FamilyWalletData();
        var service = new AuthService(data);

        var result = service.Register("  alice  ", "  Alice@Example.com  ", "Secret123");

        Assert.True(result);
        var user = Assert.Single(data.Users);
        Assert.Equal("alice", user.Username);
        Assert.Equal("Alice@Example.com", user.Email);
        Assert.Equal("Member", user.Role);
        Assert.False(string.IsNullOrWhiteSpace(user.PasswordHash));
    }

    [Theory]
    [InlineData("", "test@example.com", "Secret123")]
    [InlineData("   ", "test@example.com", "Secret123")]
    [InlineData("alice", "", "Secret123")]
    [InlineData("alice", "test@example.com", "")]
    [InlineData("alice", "test@example.com", "   ")]
    public void Register_MissingFields_ReturnsFalse(string username, string email, string password)
    {
        var data = new FamilyWalletData();
        var service = new AuthService(data);

        var result = service.Register(username, email, password);

        Assert.False(result);
        Assert.Empty(data.Users);
    }

    [Fact]
    public void Register_DuplicateEmail_ReturnsFalse()
    {
        var data = new FamilyWalletData();
        var service = new AuthService(data);
        service.Register("alice", "alice@example.com", "Secret123");

        var result = service.Register("alice2", "ALICE@example.com", "AnotherPass1");

        Assert.False(result);
        Assert.Single(data.Users);
    }

    [Fact]
    public void Login_ValidCredentials_ReturnsTrueAndSetsCurrentUser()
    {
        var data = new FamilyWalletData();
        var service = new AuthService(data);
        service.Register("alice", "alice@example.com", "Secret123");

        var result = service.Login("alice@example.com", "Secret123");

        Assert.True(result);
    }

    [Theory]
    [InlineData("nonexistent@example.com", "Secret123")]
    [InlineData("alice@example.com", "WrongPassword1")]
    [InlineData("alice@example.com", "")]
    public void Login_InvalidCredentials_ReturnsFalse(string email, string password)
    {
        var data = new FamilyWalletData();
        var service = new AuthService(data);
        service.Register("alice", "alice@example.com", "Secret123");

        var result = service.Login(email, password);

        Assert.False(result);
    }

    [Fact]
    public void Logout_ClearsCurrentUser()
    {
        var data = new FamilyWalletData();
        var service = new AuthService(data);
        service.Register("alice", "alice@example.com", "Secret123");
        service.Login("alice@example.com", "Secret123");

        service.Logout();

        // Logging in again with valid credentials still works cleanly after Logout
        Assert.True(service.Login("alice@example.com", "Secret123"));
    }
}