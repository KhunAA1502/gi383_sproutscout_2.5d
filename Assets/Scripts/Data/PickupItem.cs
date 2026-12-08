using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public ItemData itemData; // ใส่ข้อมูลไอเทม (ScriptableObject) ตรงนี้ใน Inspector
    public int amount = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ตรวจสอบว่าเป็นผู้เล่นหรือไม่ (ใช้ Tag "Player")
        if (other.CompareTag("Player"))
        {
            PickupItemLogic();
        }
    }

    private void PickupItemLogic()
    {
        InventoryManager inventory = InventoryManager.instance;

        if (inventory != null && itemData != null)
        {
            inventory.AddItem(itemData, amount);
            Debug.Log($"<color=green>เก็บ {itemData.itemName} x{amount} แล้ว!</color>");
            Destroy(gameObject);
        }
    }
}