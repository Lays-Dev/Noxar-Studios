
using UnityEngine;
using System;
using System.Collections.Generic;

public class ItemEquipmentManager : MonoBehaviour
{
    public static ItemEquipmentManager Instance;

    // Stores regular clothing items by equipment slot.
    private Dictionary<EquipmentSlot, ItemData> equippedItems =
        new Dictionary<EquipmentSlot, ItemData>();

    // Stores multiple Kitchen decorations at the same time.
    private List<ItemData> equippedDecorations =
        new List<ItemData>();

    public event Action OnEquipmentChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Equip an item.
    public void EquipItem(ItemData item)
    {
        if (item == null)
            return;

        // Make sure the player owns the item.
        if (ItemCollectionManager.Instance == null ||
            !ItemCollectionManager.Instance.IsItemUnlocked(item))
        {
            Debug.LogWarning("You have not unlocked this item!");
            return;
        }

        // DECORATIONS
        // Decorations can be equipped together.
        if (item.isKitchenDecoration)
        {
            if (!equippedDecorations.Contains(item))
            {
                equippedDecorations.Add(item);
            }

            item.isEquipped = true;

            Debug.Log(item.itemName + " decoration equipped!");

            OnEquipmentChanged?.Invoke();
            return;
        }

        // REGULAR EQUIPMENT
        // Replace the item currently in this slot.
        equippedItems[item.equipmentSlot] = item;

        item.isEquipped = true;

        Debug.Log(
            item.itemName + " equipped in " + item.equipmentSlot
        );

        OnEquipmentChanged?.Invoke();
    }

    // Unequip a specific item.
    public void UnequipItem(ItemData item)
    {
        if (item == null)
            return;

        // Remove a decoration individually.
        if (item.isKitchenDecoration)
        {
            if (equippedDecorations.Contains(item))
            {
                equippedDecorations.Remove(item);

                item.isEquipped = false;

                Debug.Log("Unequipped decoration: " + item.itemName);

                OnEquipmentChanged?.Invoke();
            }

            return;
        }

        // Remove regular equipment from its slot.
        if (equippedItems.ContainsKey(item.equipmentSlot) &&
            equippedItems[item.equipmentSlot] == item)
        {
            equippedItems.Remove(item.equipmentSlot);

            item.isEquipped = false;

            Debug.Log("Unequipped: " + item.itemName);

            OnEquipmentChanged?.Invoke();
        }
    }

    // Existing slot-based unequip function.
    // This is kept for compatibility with other scripts.
    public void UnequipItem(EquipmentSlot slot)
    {
        if (equippedItems.ContainsKey(slot))
        {
            ItemData oldItem = equippedItems[slot];

            oldItem.isEquipped = false;

            equippedItems.Remove(slot);

            Debug.Log("Unequipped: " + slot);

            OnEquipmentChanged?.Invoke();
        }
    }

    // Get regular equipment from a slot.
    public ItemData GetEquippedItem(EquipmentSlot slot)
    {
        if (equippedItems.ContainsKey(slot))
            return equippedItems[slot];

        return null;
    }

    // Check whether a particular item is equipped.
    public bool IsEquipped(ItemData item)
    {
        if (item == null)
            return false;

        // Check the decorations list.
        if (item.isKitchenDecoration)
        {
            return equippedDecorations.Contains(item);
        }

        // Check regular equipment.
        return GetEquippedItem(item.equipmentSlot) == item;
    }

    // Get all currently equipped Kitchen decorations.
    public List<ItemData> GetEquippedDecorations()
    {
        return new List<ItemData>(equippedDecorations);
    }
}
