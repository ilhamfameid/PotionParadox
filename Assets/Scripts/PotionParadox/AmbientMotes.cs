using System.Collections.Generic;
using UnityEngine;

// Butiran debu bercahaya yang melayang pelan di dalam ruangan, supaya ruangan terasa hidup.
// Memakai sprite lembut (glow_blob); jumlahnya sedikit dan tidak berat.
public class AmbientMotes : MonoBehaviour
{
    [SerializeField] private Sprite sprite;
    [SerializeField] private Vector2 areaCenter = new Vector2(0f, 0.3f);
    [SerializeField] private Vector2 areaSize = new Vector2(11f, 6.5f);
    [SerializeField] private int maxAlive = 18;
    [SerializeField] private Color color = new Color(1f, 0.85f, 0.6f, 0.45f);
    [SerializeField] private float size = 0.09f;
    [SerializeField] private float riseSpeed = 0.12f;
    [SerializeField] private float driftSpeed = 0.06f;
    [SerializeField] private Vector2 lifeRange = new Vector2(6f, 11f);
    [SerializeField] private int sortingOrder = 15;

    private class Mote
    {
        public Transform tf;
        public SpriteRenderer sr;
        public float age;
        public float life;
        public float baseScale;
        public float vx;
        public float vy;
        public float phase;
    }

    private readonly List<Mote> motes = new List<Mote>();
    private float fit = 1f;

    private void Start()
    {
        if (sprite == null) return;
        fit = sprite.bounds.size.x > 0f ? size / sprite.bounds.size.x : 1f;

        for (int i = 0; i < maxAlive; i++)
        {
            GameObject go = new GameObject("Mote");
            go.transform.SetParent(transform, false);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;

            Mote m = new Mote { tf = go.transform, sr = sr };
            Respawn(m);
            m.age = Random.value * m.life; // usia acak agar tidak muncul serentak
            motes.Add(m);
        }
    }

    private void Respawn(Mote m)
    {
        m.age = 0f;
        m.life = Random.Range(lifeRange.x, lifeRange.y);
        m.baseScale = Random.Range(0.6f, 1.4f);
        m.vx = Random.Range(-driftSpeed, driftSpeed);
        m.vy = riseSpeed * Random.Range(0.5f, 1.3f);
        m.phase = Random.value * 6.28f;
        m.tf.position = new Vector3(
            areaCenter.x + Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f),
            areaCenter.y + Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f),
            0f);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        for (int i = 0; i < motes.Count; i++)
        {
            Mote m = motes[i];
            m.age += dt;
            if (m.age >= m.life)
            {
                Respawn(m);
                continue;
            }

            float t = m.age / m.life;
            Vector3 pos = m.tf.position;
            pos.x += (m.vx + Mathf.Sin(m.age * 0.8f + m.phase) * 0.03f) * dt;
            pos.y += m.vy * dt;
            m.tf.position = pos;

            // Muncul pelan, bertahan, lalu memudar; sedikit berkelip.
            float fade = t < 0.25f ? t / 0.25f : (t > 0.7f ? 1f - (t - 0.7f) / 0.3f : 1f);
            float twinkle = 0.8f + 0.2f * Mathf.Sin(m.age * 3f + m.phase);
            Color c = color;
            c.a *= Mathf.Clamp01(fade) * twinkle;
            m.sr.color = c;
            m.tf.localScale = Vector3.one * (fit * m.baseScale);
        }
    }
}
