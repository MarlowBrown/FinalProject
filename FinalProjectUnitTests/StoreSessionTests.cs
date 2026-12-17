using FinalProject;
using FinalProject.Models;
using Microsoft.AspNetCore.Http;
using Moq;

namespace FinalProjectUnitTests;

public class StoreSessionTests
{
    
    [Fact]
    public void TestStoreItemsIsEmpty()
    {
        var session = new Mock<ISession>();
        session.Setup(s => s.Keys).Returns(new List<string>());

        var storeSession = new StoreSession(session.Object);

        Assert.Empty(storeSession.GetStoreItems());
    }
    
    [Fact]
    public void TestSingleStoreItem()
    {
        InMemorySession session = new InMemorySession();
        StoreSession storeSession = new StoreSession(session);

        StoreItem item = new StoreItem
        {
            StoreItemId = 1,
            Name = "Test Name",
            Description = "Test Description",
            Price = 10f
        };

        List<StoreItem> items = new List<StoreItem>
        {
            item
        };
        
        storeSession.SetStoreItems(items);
        List<StoreItem> result = storeSession.GetStoreItems();
        
        Assert.Single(result);
        Assert.Equal(item.StoreItemId, result[0].StoreItemId);
        Assert.Equal(item.Name, result[0].Name);
        Assert.Equal(item.Description, result[0].Description);
        Assert.Equal(item.Price, result[0].Price);
    }

    [Fact]
    public void TestRemovingStoreItem()
    {
        var session = new Mock<ISession>();
        StoreSession storeSession = new StoreSession(session.Object);

        storeSession.RemoveStoreItems();

        Assert.Empty(storeSession.GetStoreItems());
    }
}