// Daftar bahan, jenis potion, dan resep. Dua bahan berbeda menghasilkan satu potion:
//   Herb + Crystal  -> Potion Biru
//   Herb + Jamur    -> Potion Ungu
//   Crystal + Jamur -> Potion Hijau
public enum IngredientType
{
    Herb,
    Crystal,
    Mushroom
}

public enum PotionType
{
    None,
    Blue,
    Purple,
    Green
}

public static class Recipes
{
    public static PotionType Brew(IngredientType a, IngredientType b)
    {
        if (a == b) return PotionType.None;

        bool herb = a == IngredientType.Herb || b == IngredientType.Herb;
        bool crystal = a == IngredientType.Crystal || b == IngredientType.Crystal;
        bool mushroom = a == IngredientType.Mushroom || b == IngredientType.Mushroom;

        if (herb && crystal) return PotionType.Blue;
        if (herb && mushroom) return PotionType.Purple;
        if (crystal && mushroom) return PotionType.Green;
        return PotionType.None;
    }

    public static string IngredientName(IngredientType type)
    {
        switch (type)
        {
            case IngredientType.Herb: return "Herb";
            case IngredientType.Crystal: return "Crystal";
            case IngredientType.Mushroom: return "Jamur";
            default: return "-";
        }
    }

    public static string PotionName(PotionType potion)
    {
        switch (potion)
        {
            case PotionType.Blue: return "Biru";
            case PotionType.Purple: return "Ungu";
            case PotionType.Green: return "Hijau";
            default: return "-";
        }
    }

    public static string RecipeText(PotionType potion)
    {
        switch (potion)
        {
            case PotionType.Blue: return "Herb + Crystal";
            case PotionType.Purple: return "Herb + Jamur";
            case PotionType.Green: return "Crystal + Jamur";
            default: return "-";
        }
    }

    public static string ColorHex(PotionType potion)
    {
        switch (potion)
        {
            case PotionType.Blue: return "6FB5FF";
            case PotionType.Purple: return "C48BFF";
            case PotionType.Green: return "6FE3A0";
            default: return "FFFFFF";
        }
    }

    // Nama potion berwarna (rich text TextMeshPro).
    public static string Colored(PotionType potion)
    {
        return "<color=#" + ColorHex(potion) + ">Potion " + PotionName(potion) + "</color>";
    }
}
