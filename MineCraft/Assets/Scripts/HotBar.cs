using UnityEngine;
using UnityEngine.UI;

public class HotBar : MonoBehaviour
{

    World world;

    public PlayerMovement player;
    public RectTransform highlight;
    public ItemSlot[] itemSlots;
    public Image selectedItemImage;

    public byte SelectedItem => itemSlots[slotIndex].itemID;

    int slotIndex = 0;

    private void Start()
    {

        world = GameObject.Find("World").GetComponent<World>();

        if (itemSlots == null || itemSlots.Length == 0)
        {
            Debug.LogError("itemSlots is not initialized or is empty.");
            return;
        }

        // Populate itemSlots just for testing
        foreach (ItemSlot slot in itemSlots)
        {
            if (slot.itemID >= 0 && slot.itemID < world.blockTypes.Count)
            {
                slot.itemCount = 1;
                slot.icon.sprite = world.blockTypes[slot.itemID].icon;
                slot.icon.enabled = true;
            }
            else
            {
                slot.itemID = 255;
                slot.icon.enabled = false;
            }
        }

        UpdateSelectedItemImage();
    }

    private void UpdateSelectedItemImage()
    {
        if (slotIndex >= 0 && slotIndex < itemSlots.Length)
        {
            if (itemSlots[slotIndex].itemID < 0 || itemSlots[slotIndex].itemID > 8)
            {
                selectedItemImage.sprite = null;
                selectedItemImage.enabled = false;
            }
            else
            {
                selectedItemImage.sprite = world.blockTypes[itemSlots[slotIndex].itemID].icon;
                selectedItemImage.sprite = world.blockTypes[itemSlots[slotIndex].itemID].icon;
                selectedItemImage.enabled = true;

                if (itemSlots[slotIndex].itemCount > 1)
                {
                    itemSlots[slotIndex].itemCountText.text = itemSlots[slotIndex].itemCount.ToString();
                }
                else
                {
                    itemSlots[slotIndex].itemCountText.text = "";
                }
            }
        }
        else
        {
            Debug.LogError("slotIndex is out of range in UpdateSelectedItemImage.");
        }
    }

    private void Update()
    {
        if (itemSlots == null || itemSlots.Length == 0)
            return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {

            if (scroll > 0)
                slotIndex--;
            else
                slotIndex++;

            if (slotIndex > itemSlots.Length - 1)
                slotIndex = 0;
            if (slotIndex < 0)
                slotIndex = itemSlots.Length - 1;

            if (slotIndex >= 0 && slotIndex < itemSlots.Length)
            {
                highlight.position = itemSlots[slotIndex].icon.transform.position;
                //UpdateSelectedItemImage();
            }
            else
            {
                Debug.LogError("slotIndex is out of range in Update.");
            }
        }

        //Press delete to remove item from hotbar
        if (Input.GetKeyDown(KeyCode.Delete))
        {
            RemoveCurrentItem(1);
        }

        //Press 1 to add item to hotbar (just for testing)
        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            AddItem(itemSlots[slotIndex].itemID, 1);
        }

    }

    public void RemoveCurrentItem(int count = 1)
    {
        if (slotIndex >= 0 && slotIndex < itemSlots.Length)
        {
            if (itemSlots[slotIndex].itemID != 255)
            {
                itemSlots[slotIndex].itemCount -= count;

                if (itemSlots[slotIndex].itemCount <= 0)
                {
                    itemSlots[slotIndex].itemID = 255;
                    itemSlots[slotIndex].icon.enabled = false;

                    if (itemSlots[slotIndex].itemCountText != null)
                    {
                        itemSlots[slotIndex].itemCountText.text = "";
                    }
                }
                else
                {
                    UpdateItemSlotUI(slotIndex);
                }

                Debug.Log($"Removed {count} item(s) from slot {slotIndex}. Remaining: {itemSlots[slotIndex].itemCount}");
            }
        }
        else
        {
            Debug.LogError("Invalid slotIndex in RemoveCurrentItem.");
        }
    }

    //We don't use that for now
    private void UpdateItemSlotUI(int index)
    {
        if (index >= 0 && index < itemSlots.Length)
        {
            ItemSlot slot = itemSlots[index];

            if (slot.icon != null)
            {
                slot.icon.enabled = slot.itemID != 255;
            }

            if (slot.itemCountText != null)
            {
                if (slot.itemCount > 1)
                {
                    slot.itemCountText.text = slot.itemCount.ToString();
                }
                else
                {
                    slot.itemCountText.text = "";
                }
            }
            else
            {
                Debug.LogWarning($"itemCountText is not assigned in slot {index}.");
            }
        }
        else
        {
            Debug.LogError("Index out of range in UpdateItemSlotUI.");
        }
    }






    public void AddItem(byte itemID, int count = 1)
    {
        if (itemID >= world.blockTypes.Count)
        {
            Debug.LogError($"Invalid itemID ({itemID}). It exceeds the available block types.");
            return;
        }

        for (int i = 0; i < itemSlots.Length; i++)
        {
            if (itemSlots[i].itemID == itemID && itemSlots[i].itemCount < 64)
            {
                int availableSpace = 64 - itemSlots[i].itemCount;
                int amountToAdd = Mathf.Min(count, availableSpace);

                itemSlots[i].itemCount += amountToAdd;
                UpdateItemSlotUI(i);
                Debug.Log($"Added {amountToAdd} items to slot {i}. Total count: {itemSlots[i].itemCount}.");

                if (count > amountToAdd)
                {
                    AddItem(itemID, count - amountToAdd);
                }
                return;
            }
        }

        for (int i = 0; i < itemSlots.Length; i++)
        {
            if (itemSlots[i].itemID == 255)
            {
                itemSlots[i].itemID = itemID;
                itemSlots[i].itemCount = Mathf.Min(count, 64);
                itemSlots[i].icon.sprite = world.blockTypes[itemID].icon;
                itemSlots[i].icon.enabled = true;
                UpdateItemSlotUI(i);
                Debug.Log($"Item {itemID} has been added to slot {i} with count {itemSlots[i].itemCount}.");

                if (count > 64)
                {
                    AddItem(itemID, count - 64);
                }
                return;
            }
        }

        Debug.LogWarning("No empty slots available in the hotbar.");
    }

}

[System.Serializable]
public class ItemSlot
{
    public byte itemID;
    public int itemCount = 1;
    public Image icon;
    public Text itemCountText;
}
