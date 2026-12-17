using FinalProject.Models;
using FinalProject.Models.CartLogic;

namespace FinalProjectUnitTests;

public class CartTests
{
    [Fact]
    public void TestEmptyCart()
    {
        Cart cart = new Cart(new List<StoreItem>());

        Assert.Empty(cart.GetItems());
        Assert.Equal(0f, cart.GetTotalPrice());
    }

    [Fact]
    public void TestSingleCartItem()
    {
        StoreItem item = new StoreItem
        {
            StoreItemId = 1,
            Name = "Test",
            Description = "Test",
            Price = 10f
        };

        Cart cart = new Cart(new List<StoreItem> { item });

        var items = cart.GetItems();
        Assert.Single(items);
        Assert.Equal(1, items[0].Value);
        Assert.Equal(item.StoreItemId, items[0].Key.StoreItemId);
        Assert.Equal(10f, cart.GetTotalPrice());
    }

    [Fact]
    public void TestMultipleItems()
    {
        StoreItem item1 = new StoreItem
        {
            StoreItemId = 1, 
            Name = "A", 
            Description = "A", 
            Price = 5f 
        };
        
        StoreItem item2 = new StoreItem
        {
            StoreItemId = 2, 
            Name = "B", 
            Description = "B", 
            Price = 7.5f 
        };
        
        StoreItem item3 = new StoreItem
        {
            StoreItemId = 3, 
            Name = "C", 
            Description = "C", 
            Price = 2.25f 
        };

        Cart cart = new Cart(new List<StoreItem> { item1, item2, item3 });

        var items = cart.GetItems();
        Assert.Equal(3, items.Count);
        Assert.All(items, kv => Assert.Equal(1, kv.Value));
        Assert.Equal(5f + 7.5f + 2.25f, cart.GetTotalPrice());
    }

    [Fact]
    public void TestSameItemMultipleTimes()
    {
        var item = new StoreItem
        {
            StoreItemId = 10,
            Name = "A",
            Description = "A",
            Price = 4f
        };

        var cart = new Cart(new List<StoreItem> { item, item, item });

        var items = cart.GetItems();
        Assert.Single(items);
        Assert.Equal(3, items[0].Value);
        Assert.Equal(12f, cart.GetTotalPrice());
    }
    
    [Fact]
    public void MixedQuantities_CorrectTotal()
    {
        StoreItem cheap = new StoreItem 
        { 
            StoreItemId = 1,
            Name = "A", 
            Description = "A", 
            Price = 1.5f 
        };
        
        var expensive = new StoreItem
        {
            StoreItemId = 2, 
            Name = "B", 
            Description = "B",
            Price = 20f 
        };

        Cart cart = new Cart(new List<StoreItem>
        {
            cheap,
            expensive,
            cheap,
            expensive,
            expensive
        });

        var items = cart.GetItems();
        Assert.Equal(2, items.Count);

        var cheapEntry = items.First(kv => kv.Key.StoreItemId == 1);
        var expensiveEntry = items.First(kv => kv.Key.StoreItemId == 2);

        Assert.Equal(2, cheapEntry.Value);
        Assert.Equal(3, expensiveEntry.Value);
        Assert.Equal(1.5f * 2 + 20f * 3, cart.GetTotalPrice());
    }
}