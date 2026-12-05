using UnityEngine;

public class DeliveryStation : InteractableObject
{
    public override void Interact(PlayerInventory inventory)
    {
        if (inventory == null || GameManager.Instance == null) return;

        if (!inventory.HasPotion)
        {
            GameManager.Instance.SetStatus("Belum ada potion untuk dikirim. Racik dulu di Cauldron!");
            return;
        }

        PotionType potion = inventory.CurrentPotion;
        inventory.ClearPotion();
        GameManager.Instance.SubmitPotion(potion);
    }
}
