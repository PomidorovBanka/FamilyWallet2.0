using FamilyWallet.Core.Models;
using FamilyWallet.Core.Services;

namespace FamilyWallet.Test.Services;

public class FamilyManagementServiceTest
{
    [Fact]
    public void CreateFamilyGroup_ValidGroupName_AddsGroup()
    {
        var data = new FamilyWalletData();
        var service = new FamilyManagementService(data);

        service.CreateFamilyGroup("  Smith Family  ");

        var group = Assert.Single(data.FamilyGroups);
        Assert.Equal("Smith Family", group.Name);
        Assert.Empty(group.MemberIds);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateFamilyGroup_InvalidGroupName_ThrowsArgumentException(string groupName)
    {
        var service = new FamilyManagementService(new FamilyWalletData());

        Assert.Throws<ArgumentException>(() => service.CreateFamilyGroup(groupName));
    }

    [Fact]
    public void AddMember_ValidFamilyAndUserIds_AddsMemberToFamily()
    {
        var group = new FamilyGroupModel { Id = "fam1", Name = "Home" };
        var user = new UserModel { Id = "u1", Username = "bob", Email = "bob@example.com" };
        var data = new FamilyWalletData
        {
            FamilyGroups = { group },
            Users = { user }
        };
        var service = new FamilyManagementService(data);

        service.AddMember("fam1", "u1");
        service.AddMember("fam1", "u1"); // idempotent, does not duplicate

        Assert.Single(group.MemberIds, id => id == "u1");
    }

    [Fact]
    public void AddMember_FamilyNotFound_ThrowsArgumentException()
    {
        var data = new FamilyWalletData
        {
            Users = { new UserModel { Id = "u1", Username = "bob" } }
        };
        var service = new FamilyManagementService(data);

        Assert.Throws<ArgumentException>(() => service.AddMember("missing-fam", "u1"));
    }

    [Fact]
    public void AddMember_UserNotFound_ThrowsArgumentException()
    {
        var data = new FamilyWalletData
        {
            FamilyGroups = { new FamilyGroupModel { Id = "fam1", Name = "Home" } }
        };
        var service = new FamilyManagementService(data);

        Assert.Throws<ArgumentException>(() => service.AddMember("fam1", "missing-user"));
    }

    [Fact]
    public void GetFamilyMembers_ExistingFamilyWithMembers_ReturnsMembers()
    {
        var u1 = new UserModel { Id = "u1", Username = "alice" };
        var u2 = new UserModel { Id = "u2", Username = "bob" };
        var u3 = new UserModel { Id = "u3", Username = "charlie" };
        var group = new FamilyGroupModel
        {
            Id = "fam1",
            Name = "Home",
            MemberIds = { "u1", "u3" }
        };
        var data = new FamilyWalletData
        {
            Users = { u1, u2, u3 },
            FamilyGroups = { group }
        };
        var service = new FamilyManagementService(data);

        var members = service.GetFamilyMembers("fam1").ToList();

        Assert.Equal(2, members.Count);
        Assert.Contains(members, m => m.Id == "u1");
        Assert.Contains(members, m => m.Id == "u3");
        Assert.DoesNotContain(members, m => m.Id == "u2");
    }

    [Fact]
    public void GetFamilyMembers_FamilyNotFound_ReturnsEmpty()
    {
        var service = new FamilyManagementService(new FamilyWalletData());

        var members = service.GetFamilyMembers("nonexistent");

        Assert.Empty(members);
    }
}