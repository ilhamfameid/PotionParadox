using UnityEngine;

// Denyut cahaya lembut untuk sprite glow (ukuran dan transparansi naik-turun pelan).
[RequireComponent(typeof(SpriteRenderer))]
public class GlowPulse : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float scaleAmount = 0.06f;
    [SerializeField] private float alphaAmount = 0.12f;

    private SpriteRenderer sr;
    private Vector3 baseScale;
    private float baseAlpha;
    private float offset;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        baseAlpha = sr.color.a;
        offset = Random.value * 6.28f;
    }

    private void Update()
    {
        float s = Mathf.Sin(Time.time * speed + offset);
        transform.localScale = baseScale * (1f + s * scaleAmount);

        Color c = sr.color;
        c.a = Mathf.Clamp01(baseAlpha + s * alphaAmount);
        sr.color = c;
    }
}
