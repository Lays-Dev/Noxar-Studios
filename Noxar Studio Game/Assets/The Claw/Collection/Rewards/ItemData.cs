
using UnityEngine;

public enum EquipmentSlot
{
    Head,
    Body,
    Accessories
}

[CreateAssetMenu(
    fileName = "New Item",
    menuName = "Claw Machine/Item"
)]
public class ItemData : ScriptableObject
{
    [Header("Item Information")]
    public string itemName;
    public Sprite itemSprite;

    [TextArea]
    public string itemDescription;

    [Header("Item Rarity")]
    public CapsuleRarity rarity;

    [Header("Equipment")]
    public EquipmentSlot equipmentSlot;

    [Header("Kitchen Decoration")]
    public bool isKitchenDecoration = false;

    [Header("Unlock Status")]
    [System.NonSerialized]
    public bool isUnlocked = false;

    [Header("Equipped Status")]
    [System.NonSerialized]
    public bool isEquipped = false;

    [Header("Outfit Animations")]
    public RuntimeAnimatorController idleAnimation;
    public RuntimeAnimatorController movementAnimation;
}


