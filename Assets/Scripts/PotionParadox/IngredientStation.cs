using UnityEngine;

public class IngredientStation : InteractableObject
{
    [SerializeField] private IngredientType ingredientType = IngredientType.Herb;

    public override void Interact(PlayerInventory inventory)
    {
        if (inventory == null || GameManager.Instance == null) return;

        if (inventory.TryCollect(ingredientType))
        {
            AudioManager.Instance?.PlaySfx(Sfx.Pickup);
            GameManager.Instance.SetStatus("Mengambil " + Recipes.IngredientName(ingredientType) + ". Cari bahan berikutnya atau racik di Cauldron!");
        }
        else
        {
            AudioManager.Instance?.PlaySfx(Sfx.PickupFail);
            GameManager.Instance.SetStatus("Tidak bisa mengambil: tangan penuh (maks. dua bahan), bahan itu sudah dibawa, atau kamu sedang membawa potion.");
        }
    }
}
