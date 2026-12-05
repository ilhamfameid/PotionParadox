using UnityEngine;

public class CauldronStation : InteractableObject
{
    public override void Interact(PlayerInventory inventory)
    {
        if (inventory == null || GameManager.Instance == null) return;

        if (inventory.TryBrew())
        {
            AudioManager.Instance?.PlaySfx(Sfx.Brew);
            GameManager.Instance.SetStatus("Potion " + Recipes.PotionName(inventory.CurrentPotion) + " berhasil diracik! Bawa ke meja pesanan.");
        }
        else
        {
            AudioManager.Instance?.PlaySfx(Sfx.BrewFail);
            if (inventory.HasPotion)
                GameManager.Instance.SetStatus("Kamu sudah membawa potion. Kirim dulu ke meja pesanan!");
            else
                GameManager.Instance.SetStatus("Butuh dua bahan berbeda untuk meracik potion.");
        }
    }
}
