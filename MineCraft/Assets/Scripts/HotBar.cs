using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotBar : MonoBehaviour {

    World world;

    public PlayerMovement player;
    public RectTransform highlight;
    public ItemSlot[] itemSlots;
    public Image selectedItemImage;

    int slotIndex = 0;

    private void Start() {

        world = GameObject.Find("World").GetComponent<World>();

        if (itemSlots == null || itemSlots.Length == 0) {
            Debug.LogError("itemSlots is not initialized or is empty.");
            return;
        }

        // Populate itemSlots just for testing
        foreach (ItemSlot slot in itemSlots) {
            if (slot.itemID >= 0 && slot.itemID < world.blockTypes.Count) {
                slot.icon.sprite = world.blockTypes[slot.itemID].icon;
                slot.icon.enabled = true;
            } else {
                slot.itemID = 255;
                slot.icon.enabled = false;
            }
        }

        UpdateSelectedItemImage();
    }

    private void UpdateSelectedItemImage() {
        if (slotIndex >= 0 && slotIndex < itemSlots.Length) {
            if (itemSlots[slotIndex].itemID < 0 || itemSlots[slotIndex].itemID > 8) {  
                selectedItemImage.sprite = null;
                selectedItemImage.enabled = false;
            } 
            else {
                selectedItemImage.sprite = world.blockTypes[itemSlots[slotIndex].itemID].icon;
                selectedItemImage.enabled = true;
            }
        } else {
            Debug.LogError("slotIndex is out of range in UpdateSelectedItemImage.");
        }
    }

    private void Update() {
        if (itemSlots == null || itemSlots.Length == 0)
            return;  

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0) {

            if (scroll > 0)
                slotIndex--;
            else
                slotIndex++;

            if (slotIndex > itemSlots.Length - 1)
                slotIndex = 0;
            if (slotIndex < 0)
                slotIndex = itemSlots.Length - 1;

            if (slotIndex >= 0 && slotIndex < itemSlots.Length) {
                highlight.position = itemSlots[slotIndex].icon.transform.position;
                UpdateSelectedItemImage();
            } else {
                Debug.LogError("slotIndex is out of range in Update.");
            }
        }

        //Press delete to remove item from hotbar
        if (Input.GetKeyDown(KeyCode.Delete))
        {
            RemoveSelectedItem();
        }

        //Press 1 to add item to hotbar (just for testing)
        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            AddItemToHotbar(2);
        }

    }

    public void RemoveSelectedItem()
    {
        if (slotIndex >= 0 && slotIndex < itemSlots.Length)
        {
            itemSlots[slotIndex].itemID = 255;

            itemSlots[slotIndex].icon.enabled = false;

            UpdateSelectedItemImage();

            Debug.Log($"Item in slot {slotIndex} has been removed.");
        }
        else
        {
            Debug.LogError("Invalid slotIndex in RemoveSelectedItem."); 
        }
    }

    public void AddItemToHotbar(byte itemID)
    {
        if (itemID >= world.blockTypes.Count)
        {
            Debug.LogError($"Invalid itemID ({itemID}). It exceeds the available block types.");
            return;
        }

        for (int i = 0; i < itemSlots.Length; i++)
        {
            if (itemSlots[i].itemID == 255)  
            {
                itemSlots[i].itemID = itemID;
                itemSlots[i].icon.sprite = world.blockTypes[itemID].icon;
                itemSlots[i].icon.enabled = true;
                Debug.Log($"Item {itemID} has been added to slot {i}.");
                return;  
            }
        }
        Debug.LogWarning("No empty slots available in the hotbar.");
    }





}

[System.Serializable]
public class ItemSlot {
    public byte itemID;
    public Image icon;
}
