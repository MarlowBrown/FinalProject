namespace FinalProject.Models.CartLogic;

public class Cart
{

    private OrderedDictionary<StoreItem, int> _itemsAndCounts;
    private float _total = 0f;
    
    public Cart(List<StoreItem> storeItems)
    {
        _itemsAndCounts = new OrderedDictionary<StoreItem, int>();
        foreach (StoreItem item in storeItems)
        {
            _total += item.Price;
            UpdateCartDictionary(item);
        }
    }

    private void UpdateCartDictionary(StoreItem storeItem)
    {
        if (_itemsAndCounts.ContainsKey(storeItem))
        {
            _itemsAndCounts[storeItem] += 1;
        }
        else
        {
            _itemsAndCounts.Add(storeItem, 1);
        }
    }

    public List<KeyValuePair<StoreItem, int>> GetItems()
    {
        return _itemsAndCounts.ToList();
    }

    public float GetTotalPrice()
    {
        return _total;
    }
    
}