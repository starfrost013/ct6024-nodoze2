//
// ND2 (Nodoze-2) UoG
// Version 1.0 (CT5010): © 2025-2026 NotDominoes Team 
// Version 2.0 (CT6024): © 2025-2027 Connor Hyde (starfrost)
//

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Inventory
/// 
/// The inventory...that the player has
/// </summary>
class Inventory
{
    public List<Item> items { get; private set; } = new();

    public void AddItem(Item item)
    {
        if (item == null)
        {
            Debug.LogError("Inventory::AddItem - item is NULL!");
            return; 
        }

        items.Add(item);    
    }

    /// <summary>
    /// get an item in the inventory by its index
    /// </summary>
    /// <param name="id"></param>
    /// <returns>NULL if the itme does not exist, otherwise its inventory</returns>
    public Item GetItemByIndex(int id)
    {
        if (id < 0
        || id >= items.Count)
        {
            return null; 
        }

        return items[id];
    }

    /// <summary>
    /// Returns a boolean indicating if inventory item id is activated.
    /// </summary>
    /// <param name="id">The ID of the inventory item to check</param>
    /// <returns>TRUE if the index is activated, FALSE if it is not activated or non-existent</returns>
    public bool IsIndexActivated(int id)
    {
        if (id < 0 
        || id >= items.Count)
        {
            Debug.LogWarning("Inventory::IsIndexActivated - Item ID " + id + " does not exist!");   
            return false;
        }

        return items[id].isActive;     
    }

    /// <summary>
    /// Checks if an inventory item exists with the id <paramref name="id"/>, and if it is, sets its active state to <paramref name="active"/>
    /// </summary>
    /// <param name="id">The ID of the inventory item to change the active state of</param>
    /// <param name="active">A boolean indicating the intended activation state of the item</param>
    /// <returns>Nothing - logs a warning message if the item ID does not exist/returns>
    public void SetActivatedIndex(int id, bool active)
    {
        if (id < 0 
        || id >= items.Count)
        {
            Debug.LogWarning("Inventory::SetActivatedIndex - Item ID " + id + " does not exist");   
            return;
        }

        items[id].isActive = active; 
    }

    /// <summary>
    /// Remove an item from the inventory list
    /// </summary>
    /// <param name="item">The item to remove</param>
    public void RemoveItem(Item item)
    {
        if (!items.Remove(item))
            Debug.LogError("Inventory::RemoveItem - item was not in the list!");
    }

    
    public void UpdateItems()
    {
        foreach (Item item in items)
        {
            item.Update();
        }     
    }

    public void FixedUpdateItems()
    {
        foreach (Item item in items)
        {
            item.FixedUpdate();
        }
    }
}