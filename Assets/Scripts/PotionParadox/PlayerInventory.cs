using UnityEngine;
using static TMPro.Examples.ObjectSpin;

public class PlayerInventory : MonoBehaviour
{
    private const int IngredientCount = 3;
    private readonly bool[] carried = new bool[IngredientCount];

    public PotionType CurrentPotion { get; private set; } = PotionType.None;

    public bool HasPotion { get { return CurrentPotion != PotionType.None; } }
    public bool HasHerb { get { return carried[(int)IngredientType.Herb]; } }
    public bool HasCrystal { get { return carried[(int)IngredientType.Crystal]; } }
    public bool HasMushroom { get { return carried[(int)IngredientType.Mushroom]; } }

    // Maksimal dua bahan berbeda sekaligus; tidak bisa mengambil bahan saat membawa potion.
    public bool TryCollect(IngredientType type)
    {
        if (HasPotion) return false;
        if (carried[(int)type]) return false;
        if (CarriedCount() >= 2) return false;

        carried[(int)type] = true;
        RefreshUI();
        return true;
    }

    public bool TryBrew()
    {
        if (HasPotion || CarriedCount() != 2) return false;

        IngredientType first = IngredientType.Herb;
        IngredientType second = IngredientType.Herb;
        int found = 0;
        for (int i = 0; i < IngredientCount; i++)
        {
            if (!carried[i]) continue;
            if (found == 0) first = (IngredientType)i;
            else second = (IngredientType)i;
            found++;
        }

        PotionType result = Recipes.Brew(first, second);
        if (result == PotionType.None) return false;

        for (int i = 0; i < IngredientCount; i++) carried[i] = false;
        CurrentPotion = result;
        RefreshUI();
        return true;
    }

    public void ClearPotion()
    {
        CurrentPotion = PotionType.None;
        RefreshUI();
    }

    public void ResetForLoop()
    {
        for (int i = 0; i < IngredientCount; i++) carried[i] = false;
        CurrentPotion = PotionType.None;
        RefreshUI();
    }

    public string GetInventoryText()
    {
        string line = "Herb: " + (HasHerb ? "OK" : "-") + "   Crystal: " + (HasCrystal ? "OK" : "-");

        if (GameManager.Instance == null || GameManager.Instance.NeedsMushroom)
            line += "   Jamur: " + (HasMushroom ? "OK" : "-");

        line += "   Potion: " + (HasPotion ? Recipes.PotionName(CurrentPotion) : "-");

        string order = GameManager.Instance != null ? GameManager.Instance.GetOrderHint() : "";
        return string.IsNullOrEmpty(order) ? line : line + "\n" + order;
    }

    private int CarriedCount()
    {
        int count = 0;
        for (int i = 0; i < IngredientCount; i++)
        {
            if (carried[i]) count++;
        }
        return count;
    }

    private void RefreshUI()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.UpdateInventoryUI(GetInventoryText());
    }
}
