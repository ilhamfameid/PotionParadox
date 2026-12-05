using UnityEngine;

// Cahaya berkedip tidak beraturan (lentera, botol bercahaya). Memakai Perlin noise agar terasa alami.
[RequireComponent(typeof(SpriteRenderer))]
public class FlickerGlow : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;            // kecepatan kedipan
    [SerializeField] private float alphaVariation = 0.35f;  // seberapa besar transparansi berubah (0 sampai 1)
    [SerializeField] private float scaleVariation = 0.08f;  // seberapa besar ukuran berubah

    private SpriteRenderer sr;
    private Vector3 baseScale;
    private float baseAlpha;
    private float seed;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        baseAlpha = sr.color.a;
        seed = Random.value * 100f;
    }

    private void Update()
    {
        float n = Mathf.PerlinNoise(seed, Time.time * speed);   // 0 sampai 1
        float k = (n - 0.5f) * 2f;                               // -1 sampai 1

        Color c = sr.color;
        c.a = Mathf.Clamp01(baseAlpha * (1f + k * alphaVariation));
        sr.color = c;
        transform.localScale = baseScale * (1f + k * scaleVariation);
    }
}
