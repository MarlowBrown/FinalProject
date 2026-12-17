using System.ComponentModel.DataAnnotations;
using FinalProject.Models;

namespace FinalProjectUnitTests;

public class ModelValidationTests {
    
    [Fact]
    public void TestValidStoreItem()
    {
        StoreItem item = new StoreItem
        {
            StoreItemId = 1, 
            Name = "Name", 
            Description = "Description", 
            Price = 10f 
        };
        Assert.Empty(Validate(item));
    }

    [Fact]
    public void TestInvalidStoreItem()
    {
        StoreItem item = new StoreItem
        {
            StoreItemId = 1, 
            Name = "", 
            Description = "Description", 
            Price = 10f
        };
        Assert.Contains(Validate(item), r => r.MemberNames.Contains("Name"));
    }

    [Fact]
    public void TestValidUsernameLogin()
    {
        UserLogin login = new UserLogin
        {
            Username = "Username",
            Password = "Password" 
        };
        Assert.Empty(Validate(login));
    }
    
    [Fact]
    public void TestInvalidUsernameLogin()
    {
        UserLogin login = new UserLogin
        {
            Username = "",
            Password = "Password" 
        };
        Assert.Contains(Validate(login), r => r.MemberNames.Contains("Username"));
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }
}