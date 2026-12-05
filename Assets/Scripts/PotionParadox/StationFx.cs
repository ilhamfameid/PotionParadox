using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Membuat stasiun terasa hidup tanpa gambar baru:
// napas halus, partikel kecil, "pop" saat dipakai, dan petunjuk tombol E saat pemain dekat.
// Dipasang otomatis oleh menu Potion Paradox > Polish Scene.
public class StationFx : MonoBehaviour
{
    [Header("Napas")]
    [SerializeField] private float breatheAmount = 0.012f;
    [SerializeField] private float breatheSpeed = 1.8f;

    [Header("Partikel")]
    [SerializeField] private Sprite particleSprite;
    [SerializeField] private Color particleColor = new Color(1f, 1f, 1f, 0.9f);
    [SerializeField] private float particlesPerSecond = 3f;
    [SerializeField] private Vector2 spawnCenter = new Vector2(0f, 0.2f);
    [SerializeField] private Vector2 spawnArea = new Vector2(0.5f, 0.1f);
    [SerializeField] private float riseSpeed = 0.5f;
    [SerializeField] private float lifetime = 1.2f;
    [SerializeField] private float particleSize = 0.12f;

    [Header("Petunjuk E")]
    [SerializeField] private Vector2 promptOffset = new Vector2(0f, 1.15f);

    [Header("Ikon bahan (opsional)")]
    [SerializeField] private Sprite iconSprite;
    [SerializeField] private float iconSize = 0.75f;
    [SerializeField] private Vector2 iconOffset = new Vector2(0f, 1.2f);

    private class Particle
    {
        public Transform tf;
        public SpriteRenderer sr;
        public float age;
        public float life;
        public float baseScale;
        public float speed;
        public float wobblePhase;
        public float wobbleAmp;
    }

    private Transform body;
    private float bodyHalfHeight;
    private Transform promptRoot;
    private Transform iconTf;
    private float iconFit = 1f;
    private bool highlighted;
    private float highlightAmount;
    private float pulse;
    private float phase;
    private float spawnTimer;
    private float particleFit = 1f;

    private readonly List<Particle> active = new List<Particle>();
    private readonly Stack<Particle> pool = new Stack<Particle>();

    private void Awake()
    {
        phase = Random.value * 6.28f;
        if (particleSprite != null && particleSprite.bounds.size.x > 0f)
            particleFit = particleSize / particleSprite.bounds.size.x;

        BuildBody();
        BuildPrompt();
        BuildIcon();
    }

    // Gambar stasiun disalin ke objek anak "Body" supaya bisa membesar/mengecil
    // tanpa ikut mengubah ukuran collider di objek utama.
    private void BuildBody()
    {
        SpriteRenderer rootSr = GetComponent<SpriteRenderer>();
        if (rootSr == null || rootSr.sprite == null) return;

        GameObject go = new GameObject("Body");
        go.transform.SetParent(transform, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = rootSr.sprite;
        sr.color = rootSr.color;
        sr.sharedMaterial = rootSr.sharedMaterial;
        sr.sortingLayerID = rootSr.sortingLayerID;
        sr.sortingOrder = rootSr.sortingOrder;
        sr.flipX = rootSr.flipX;
        rootSr.enabled = false;

        body = go.transform;
        bodyHalfHeight = rootSr.sprite.bounds.extents.y;
    }

    private void BuildPrompt()
    {
        GameObject root = new GameObject("PromptE");
        root.transform.SetParent(transform, false);
        root.transform.localPosition = new Vector3(promptOffset.x, promptOffset.y, 0f);
        root.transform.localScale = Vector3.zero;
        promptRoot = root.transform;

        if (particleSprite != null)
        {
            GameObject bg = new GameObject("Bg");
            bg.transform.SetParent(promptRoot, false);
            SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
            bgSr.sprite = particleSprite; // lingkaran lembut gelap sebagai latar huruf
            bgSr.color = new Color(0.08f, 0.05f, 0.03f, 0.85f);
            bgSr.sortingOrder = 30;
            float fit = particleSprite.bounds.size.x > 0f ? 0.55f / particleSprite.bounds.size.x : 1f;
            bg.transform.localScale = Vector3.one * fit;
        }

        GameObject label = new GameObject("Label");
        label.transform.SetParent(promptRoot, false);
        TextMeshPro text = label.AddComponent<TextMeshPro>();
        text.text = "E";
        text.fontSize = 4f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 0.9f, 0.55f, 1f);
        text.rectTransform.sizeDelta = new Vector2(1f, 1f);

        MeshRenderer mr = label.GetComponent<MeshRenderer>();
        if (mr != null) mr.sortingOrder = 31;
    }

    // Ikon bahan melayang di atas stasiun supaya pemain tahu isi stasiun ini.
    // Ikon mengecil saat petunjuk E muncul (keduanya menempati tempat yang sama).
    private void BuildIcon()
    {
        if (iconSprite == null) return;

        GameObject go = new GameObject("Icon");
        go.transform.SetParent(transform, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = iconSprite;
        sr.sortingOrder = 6;

        iconFit = iconSprite.bounds.size.x > 0f ? iconSize / iconSprite.bounds.size.x : 1f;
        iconTf = go.transform;
        iconTf.localPosition = new Vector3(iconOffset.x, iconOffset.y, 0f);
        iconTf.localScale = Vector3.one * iconFit;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        phase += dt * breatheSpeed;
        highlightAmount = Mathf.MoveTowards(highlightAmount, highlighted ? 1f : 0f, dt * 6f);
        pulse = Mathf.MoveTowards(pulse, 0f, dt * 4f);

        UpdateBody();
        UpdatePrompt();
        UpdateParticles(dt);
    }

    private void UpdateBody()
    {
        if (body == null) return;

        float breathe = Mathf.Sin(phase) * breatheAmount;
        float sy = 1f + breathe + highlightAmount * 0.04f + pulse * 0.10f;
        float sx = 1f - breathe * 0.5f + highlightAmount * 0.02f - pulse * 0.05f;
        body.localScale = new Vector3(sx, sy, 1f);
        // Dasar gambar tetap menapak: geser ke atas sebesar pertambahan tinggi.
        body.localPosition = new Vector3(0f, bodyHalfHeight * (sy - 1f), 0f);
    }

    private void UpdatePrompt()
    {
        if (promptRoot == null) return;

        float bob = Mathf.Sin(Time.time * 4f) * 0.03f;
        promptRoot.localPosition = new Vector3(promptOffset.x, promptOffset.y + bob, 0f);
        promptRoot.localScale = Vector3.one * highlightAmount;

        if (iconTf != null)
        {
            float iconBob = Mathf.Sin(Time.time * 2.5f + phase) * 0.04f;
            iconTf.localPosition = new Vector3(iconOffset.x, iconOffset.y + iconBob, 0f);
            iconTf.localScale = Vector3.one * (iconFit * (1f - highlightAmount));
        }
    }

    private void UpdateParticles(float dt)
    {
        if (particleSprite != null && particlesPerSecond > 0f)
        {
            spawnTimer += dt * particlesPerSecond;
            while (spawnTimer >= 1f)
            {
                spawnTimer -= 1f;
                Spawn();
            }
        }

        for (int i = active.Count - 1; i >= 0; i--)
        {
            Particle p = active[i];
            p.age += dt;
            float t = p.age / p.life;
            if (t >= 1f)
            {
                p.sr.enabled = false;
                active.RemoveAt(i);
                pool.Push(p);
                continue;
            }

            Vector3 pos = p.tf.localPosition;
            pos.y += p.speed * dt;
            pos.x += Mathf.Cos(p.age * 3f + p.wobblePhase) * p.wobbleAmp * dt;
            p.tf.localPosition = pos;

            float fade = t < 0.2f ? t / 0.2f : 1f - (t - 0.2f) / 0.8f;
            Color c = particleColor;
            c.a *= Mathf.Clamp01(fade);
            p.sr.color = c;
            p.tf.localScale = Vector3.one * (particleFit * p.baseScale * (1f - 0.4f * t));
        }
    }

    private void Spawn()
    {
        if (particleSprite == null) return;

        Particle p = pool.Count > 0 ? pool.Pop() : CreateParticle();
        p.age = 0f;
        p.life = lifetime * Random.Range(0.7f, 1.2f);
        p.baseScale = Random.Range(0.6f, 1.2f);
        p.speed = riseSpeed * Random.Range(0.7f, 1.3f);
        p.wobblePhase = Random.value * 6.28f;
        p.wobbleAmp = Random.Range(0.05f, 0.2f);
        p.tf.localPosition = new Vector3(
            spawnCenter.x + Random.Range(-spawnArea.x, spawnArea.x),
            spawnCenter.y + Random.Range(-spawnArea.y, spawnArea.y),
            0f);
        p.sr.enabled = true;
        active.Add(p);
    }

    private Particle CreateParticle()
    {
        GameObject go = new GameObject("Fx");
        go.transform.SetParent(transform, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = particleSprite;
        sr.sortingOrder = 5;
        sr.enabled = false;
        return new Particle { tf = go.transform, sr = sr };
    }

    // Dipanggil PlayerInteractor saat pemain masuk/keluar area stasiun.
    public void SetHighlight(bool value)
    {
        highlighted = value;
    }

    // Dipanggil PlayerInteractor saat tombol E ditekan di stasiun ini.
    public void Pulse()
    {
        pulse = 1f;
        for (int i = 0; i < 8; i++) Spawn();
    }
}
