
using UnityEngine;

public class KitchenEquippedReward : MonoBehaviour
{
    [Header("Reward Settings")]
    public ItemData cowPlushItem;

    [Header("Kitchen Object")]
    public GameObject cowPlushObject;

    private void OnEnable()
    {
        // Listen for equipment changes.
        if (ItemEquipmentManager.Instance != null)
        {
            ItemEquipmentManager.Instance.OnEquipmentChanged
                += CheckEquippedReward;
        }
    }

    private void Start()
    {
        // Check the equipment when the Kitchen loads.
        CheckEquippedReward();
    }

    private void OnDisable()
    {
        // Stop listening when this checker is disabled.
        if (ItemEquipmentManager.Instance != null)
        {
            ItemEquipmentManager.Instance.OnEquipmentChanged
                -= CheckEquippedReward;
        }
    }

    public void CheckEquippedReward()
    {
        if (ItemEquipmentManager.Instance == null)
        {
            Debug.LogError("ItemEquipmentManager not found!");
            return;
        }

        if (cowPlushItem == null)
        {
            Debug.LogError("Reward ItemData is not assigned!");
            return;
        }

        if (cowPlushObject == null)
        {
            Debug.LogError("Kitchen reward GameObject is not assigned!");
            return;
        }

        // Use IsEquipped instead of checking the old slot dictionary.
        bool isEquipped =
            ItemEquipmentManager.Instance.IsEquipped(cowPlushItem);

        // Activate or deactivate the Kitchen object.
        cowPlushObject.SetActive(isEquipped);

        Debug.Log(
            cowPlushItem.itemName +
            " Kitchen Object Active: " + isEquipped
        );
    }
}
