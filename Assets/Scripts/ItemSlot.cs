using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    public int slotIndex;
    public bool isHotbar;
    public Image iconImage; // อ้างอิง Object "Icon" ของช่อง
    public InventorySlot currentSlot;

    private ItemData currentItem => currentSlot?.item;

    private void Start() => UpdateSlotUI();

    public void UpdateSlotUI()
    {
        if (InventoryManager.instance == null) return;

        currentSlot = isHotbar ?
            InventoryManager.instance.hotbarInventory[slotIndex] :
            InventoryManager.instance.mainInventory[slotIndex];

        if (currentItem != null && currentItem.icon != null)
        {
            iconImage.sprite = currentItem.icon;
            iconImage.enabled = true;
        }
        else
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (currentItem == null) return;

        // --- คลิกซ้าย: เพื่อใช้งานหรือเลือกติดตั้งไอเท็ม ---
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (isHotbar)
            {
                // ถ้าเป็นช่อง Hotbar ให้สั่งติดตั้งไอเท็มมาที่ตัวละคร
                PlayerCombat playerCombat = FindFirstObjectByType<PlayerCombat>();
                if (playerCombat != null) playerCombat.EquipItem(currentItem, slotIndex);
            }
            else
            {
                // ถ้าอยู่ในกระเป๋าหลัก ให้ย้ายลง Hotbar
                MoveItem(InventoryManager.instance.mainInventory, InventoryManager.instance.hotbarInventory);
            }
        }
        // --- คลิกขวา: เพื่อย้ายของสลับที่ (Hotbar <-> กระเป๋าหลัก) ---
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (isHotbar)
                MoveItem(InventoryManager.instance.hotbarInventory, InventoryManager.instance.mainInventory);
            else
                MoveItem(InventoryManager.instance.mainInventory, InventoryManager.instance.hotbarInventory);
        }
    }

    private void MoveItem(List<InventorySlot> fromList, List<InventorySlot> toList)
    {
        if (currentSlot == null || currentItem == null) return;

        ItemData itemToMove = currentItem;
        int amountToMove = currentSlot.amount;

        fromList[slotIndex].item = null;
        fromList[slotIndex].amount = 0;

        if (!isHotbar)
        {
            for (int i = 0; i < fromList.Count - 1; i++)
            {
                if (fromList[i].item == null && fromList[i + 1].item != null)
                {
                    fromList[i].item = fromList[i + 1].item;
                    fromList[i].amount = fromList[i + 1].amount;
                    fromList[i + 1].item = null;
                    fromList[i + 1].amount = 0;
                }
            }
        }

        for (int i = 0; i < toList.Count; i++)
        {
            if (toList[i].item == null)
            {
                toList[i].item = itemToMove;
                toList[i].amount = amountToMove;
                break;
            }
        }

        foreach (var slot in FindObjectsByType<ItemSlot>(FindObjectsSortMode.None))
        {
            slot.UpdateSlotUI();
        }
    }
    [Header("Selection")]
    public Image highlightFrame;

    private static ItemSlot selectedHotbarSlot;

    // --- ระบบ Hotbar Selection (Highlight) ---
    public void SelectSlot()
    {
        // ถ้าช่องว่าง ไม่เลือก
        if (currentItem == null)
        {
            DeselectSlot();
            return;
        }

        // ถ้าเลือก slot เดิม ให้ deselect
        if (selectedHotbarSlot == this)
        {
            DeselectSlot();
            return;
        }

        // Deselect slot เดิม
        if (selectedHotbarSlot != null)
        {
            selectedHotbarSlot.DeselectSlot();
        }

        // Select slot ใหม่
        selectedHotbarSlot = this;
        if (highlightFrame != null)
        {
            highlightFrame.enabled = true;
        }

        // จัดการการ equip ตามประเภทไอเท็ม
        if (currentItem.itemType == ItemType.Seed)
        {
            // ปลูกเมล็ด: เริ่มโหมดปลูกทันที
            PlayerFarming playerFarming = FindFirstObjectByType<PlayerFarming>();
            if (playerFarming != null)
            {
                playerFarming.EquipSeed(currentItem, slotIndex);
                Debug.Log($"[ItemSlot] Started planting mode for {currentItem.itemName}");
            }
        }
        else if (currentItem.itemType == ItemType.RangedWeapon || currentItem.itemType == ItemType.Melee)
        {
            // ติดตั้งอาวุธ
            PlayerCombat playerCombat = FindFirstObjectByType<PlayerCombat>();
            if (playerCombat != null)
            {
                playerCombat.EquipItem(currentItem, slotIndex);
                Debug.Log($"[ItemSlot] Equipped weapon {currentItem.itemName}");
            }
        }

        Debug.Log($"[ItemSlot] Selected hotbar slot {slotIndex}");
    }

    public void DeselectSlot()
    {
        if (selectedHotbarSlot == this)
        {
            if (highlightFrame != null) highlightFrame.enabled = false;
            selectedHotbarSlot = null;

            // ต้องมีบรรทัดพวกนี้เพื่อให้ Preview หายไปเวลาเรากดยกเลิกช่อง
            PlayerCombat combat = FindFirstObjectByType<PlayerCombat>();
            if (combat != null) combat.UnequipItem();

            PlayerFarming farming = FindFirstObjectByType<PlayerFarming>();
            if (farming != null) farming.CancelPlanting();
        }
    }

    public static ItemSlot GetSelectedHotbarSlot()
    {
        return selectedHotbarSlot;
    }
}

