using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
 
// Attach to PlayerRoot.
public class InventorySystem : MonoBehaviour
{
    [Header("Capacity")]
    public int maxCapacity = 10;
 
    [Header("Events")]
    public UnityEvent<int>    onItemCountChanged;
    public UnityEvent<string> onItemAdded;
    public UnityEvent<string> onItemDropped;
 
    private List<ItemData> _items = new List<ItemData>();
    private BackpackLight  _backpackLight;
 
    public int  ItemCount => _items.Count;
    public bool IsFull   => _items.Count >= maxCapacity;
 
    void Awake() => _backpackLight = GetComponent<BackpackLight>();
 
    public bool TryAddItem(ItemData item)
    {
        if (IsFull) { Debug.Log("Backpack full!"); return false; }
        _items.Add(item);
        _backpackLight.SetItemCount(_items.Count);
        onItemCountChanged?.Invoke(_items.Count);
        onItemAdded?.Invoke(item.itemName);
        return true;
    }
 
    public ItemData DropLastItem()
    {
        if (_items.Count == 0) return null;
        ItemData dropped = _items[_items.Count - 1];
        _items.RemoveAt(_items.Count - 1);
        _backpackLight.SetItemCount(_items.Count);
        onItemCountChanged?.Invoke(_items.Count);
        onItemDropped?.Invoke(dropped.itemName);
        return dropped;
    }
 
    public bool HasItem(string itemName) =>
        _items.Exists(i => i.itemName == itemName);
 
    public IReadOnlyList<ItemData> GetItems() => _items.AsReadOnly();
}
 