//
// ND2 (Nodoze-2) UoG
// Version 1.0 (CT5010): © 2025-2026 NotDominoes Team 
// Version 2.0 (CT6024): © 2025-2027 Connor Hyde (starfrost)
// 
// InventoryUIController
// The inventory ui is controlled here. Each individual tile has this script attached; this is ENTIRELY VISUAL AND HAS NO RELATION TO THE ACTUAL INVENTORY SYSTEMN

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

class InventoryUIController : MonoBehaviour
{
    [SerializeField]
    private int inventoryIndex = 0; 
    private Item item;
    private Image inventoryImage;

    private string cachedPath = null;

    void Start()
    {
        inventoryImage = transform.parent.transform.Find("InventoryImage" + inventoryIndex).gameObject.GetComponent<Image>();
    }

    private KeyControl GetNewInputSystemKeyFromIndex()
    {
        if (!Keyboard.current.anyKey.isPressed)
            return null;  

        return Keyboard.current.FindKeyOnCurrentKeyboardLayout(('0') + inventoryIndex.ToString()) as KeyControl;

    }

    private void Update()
    {
        GameManager.player.stats.inventory.UpdateItems();
    }

    void FixedUpdate()
    {
        GameManager.player.stats.inventory.FixedUpdateItems();

        // respond to key indicated on ui
        if (Keyboard.current != null)
        {
            if (Keyboard.current.anyKey.isPressed)
            {
                KeyControl key = GetNewInputSystemKeyFromIndex();
                if (key != null && key.wasPressedThisFrame)
                {
                    OnClick();
                }
            }   
        }

        // hacky       
        if (item != null
        && inventoryIndex < GameManager.player.stats.inventory.items.Count)
        {
            item = GameManager.player.stats.inventory.items[inventoryIndex];

            if (inventoryImage
            && item.inventoryPreviewImagePath != cachedPath) // if the item changed, 
            {
                inventoryImage.sprite = AssetManager.LoadAsset<Sprite>(item.inventoryPreviewImagePath);
                cachedPath = item.inventoryPreviewImagePath;
            }
        } 
        else
            inventoryImage.sprite = null;
    }

    public void OnClick()
    {
        GameManager.player.stats.inventory.SetActivatedIndex(inventoryIndex, GameManager.player.stats.inventory.IsIndexActivated(inventoryIndex));
    }
}