namespace FinalProject.Models.CartLogic;

public class Cart
{

    private Dictionary<int, int> _itemIdsToCounts;
    private Dictionary<int, StoreItem> _itemIdsToItems;
    private float _total = 0f;
    
    public Cart(List<StoreItem> storeItems)
    {
        _itemIdsToItems = new Dictionary<int, StoreItem>();
        _itemIdsToCounts = new Dictionary<int, int>();
        foreach (StoreItem item in storeItems)
        {
            _total += item.Price;
            UpdateCartDictionary(item);
        }
    }

    private void UpdateCartDictionary(StoreItem storeItem)
    {
        if (!_itemIdsToItems.ContainsKey(storeItem.StoreItemId))
        {
            _itemIdsToItems.Add(storeItem.StoreItemId, storeItem);
            _itemIdsToCounts.Add(storeItem.StoreItemId, 1);
        }
        else
        {
            int currentCount = _itemIdsToCounts[storeItem.StoreItemId];
            currentCount += 1;
            _itemIdsToCounts[storeItem.StoreItemId] = currentCount;
        }
    }

    public List<KeyValuePair<StoreItem, int>> GetItems()
    {
        List<KeyValuePair<StoreItem, int>> storePairs = new List<KeyValuePair<StoreItem, int>>();
        foreach (int itemId in _itemIdsToItems.Keys)
        {
            StoreItem storeItem = _itemIdsToItems[itemId];
            int count = _itemIdsToCounts[itemId];
            storePairs.Add(new KeyValuePair<StoreItem, int>(storeItem, count));
        }

        return storePairs;
    }

    public float GetTotalPrice()
    {
        return _total;
    }
    
}