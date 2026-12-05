using UnityEngine;
using static TMPro.Examples.ObjectSpin;

// Menampilkan bahan/potion yang sedang dibawa sebagai ikon kecil di atas kepala Player.
// Pasang di root Player (bersama PlayerInventory). Sprite diisi otomatis oleh menu Potion Paradox > Setup Levels.
[RequireComponent(typeof(PlayerInventory))]
public class PlayerCarryIndicator : MonoBehaviour
{
    [Header("Ikon bahan")]
    [SerializeField] private Sprite herbSprite;
    [SerializeField] private Sprite crystalSprite;
    [SerializeField] private Sprite mushroomSprite;

    [Header("Ikon potion")]
    [SerializeField] private Sprite bluePotionSprite;
    [SerializeField] private Sprite purplePotionSprite;
    [SerializeField] private Sprite greenPotionSprite;

    [Header("Tampilan")]
    [SerializeField] private Vector2 offset = new Vector2(0f, 0.95f); // posisi di atas kepala
    [SerializeField] private float iconSize = 0.45f;                  // lebar ikon (satuan Unity)
    [SerializeField] private float spacing = 0.5f;                    // jarak jika membawa dua bahan
    [SerializeField] private int sortingOrder = 20;
    [SerializeField] private float bobAmount = 0.04f;
    [SerializeField] private float bobSpeed = 4f;

    private class Icon
    {
        public Transform tf;
        public SpriteRenderer sr;
        public float fit;
        public float amount;
    }

    private PlayerInventory inventory;
    private Icon herb;
    private Icon crystal;
    private Icon mushroom;
    private Icon bluePotion;
    private Icon purplePotion;
    private Icon greenPotion;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
        herb = CreateIcon("CarryHerb", herbSprite);
        crystal = CreateIcon("CarryCrystal", crystalSprite);
        mushroom = CreateIcon("CarryMushroom", mushroomSprite);
        bluePotion = CreateIcon("CarryPotionBlue", bluePotionSprite);
        purplePotion = CreateIcon("CarryPotionPurple", purplePotionSprite);
        greenPotion = CreateIcon("CarryPotionGreen", greenPotionSprite);
    }

    private Icon CreateIcon(string iconName, Sprite sprite)
    {
        GameObject go = new GameObject(iconName);
        go.transform.SetParent(transform, false);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        sr.enabled = false;

        float fit = (sprite != null && sprite.bounds.size.x > 0f) ? iconSize / sprite.bounds.size.x : 1f;
        return new Icon { tf = go.transform, sr = sr, fit = fit, amount = 0f };
    }

    private void Update()
    {
        PotionType potion = inventory.CurrentPotion;
        bool noPotion = potion == PotionType.None;
        bool showHerb = noPotion && inventory.HasHerb;
        bool showCrystal = noPotion && inventory.HasCrystal;
        bool showMushroom = noPotion && inventory.HasMushroom;

        // Jika membawa dua bahan, tampilkan berdampingan.
        int count = (showHerb ? 1 : 0) + (showCrystal ? 1 : 0) + (showMushroom ? 1 : 0);
        float[] slots = count >= 2
            ? new float[] { -spacing * 0.5f, spacing * 0.5f }
            : new float[] { 0f, 0f };

        int slot = 0;
        float herbX = 0f;
        float crystalX = 0f;
        float mushroomX = 0f;
        if (showHerb) { herbX = slots[Mathf.Min(slot, 1)]; slot++; }
        if (showCrystal) { crystalX = slots[Mathf.Min(slot, 1)]; slot++; }
        if (showMushroom) { mushroomX = slots[Mathf.Min(slot, 1)]; slot++; }

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;

        Animate(herb, showHerb, herbX, bob);
        Animate(crystal, showCrystal, crystalX, bob);
        Animate(mushroom, showMushroom, mushroomX, bob);
        Animate(bluePotion, potion == PotionType.Blue, 0f, bob);
        Animate(purplePotion, potion == PotionType.Purple, 0f, bob);
        Animate(greenPotion, potion == PotionType.Green, 0f, bob);
    }

    private void Animate(Icon icon, bool visible, float x, float bob)
    {
        // Muncul dan hilang dengan efek membesar/mengecil singkat.
        icon.amount = Mathf.MoveTowards(icon.amount, visible ? 1f : 0f, Time.deltaTime * 8f);
        icon.sr.enabled = icon.amount > 0.01f;
        icon.tf.localPosition = new Vector3(offset.x + x, offset.y + bob, 0f);
        icon.tf.localScale = Vector3.one * (icon.fit * icon.amount);
    }
}
