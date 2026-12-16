using FinalProject.Models;

namespace FinalProject;

public class StoreSession
{

    private const string StoreItemsListKey = "StoreItems";
    private const string StoreItemsListCountKey = "StoreItemsCount";

    private ISession _session;

    public StoreSession(ISession session)
    {
        _session = session;
    }

    public void SetStoreItems(List<StoreItem> storeItems)
    {
        _session.SetObject(StoreItemsListKey, storeItems);
        _session.SetInt32(StoreItemsListCountKey, storeItems.Count);
    }

    public List<StoreItem> GetStoreItems()
    {
        if (!_session.Keys.Contains(StoreItemsListKey))
        {
            return new List<StoreItem>();
        }
        return _session.GetObject<List<StoreItem>>(StoreItemsListKey);
    }

    public void RemoveStoreItems()
    {
        _session.Remove(StoreItemsListKey);
        _session.Remove(StoreItemsListCountKey);
    }


}