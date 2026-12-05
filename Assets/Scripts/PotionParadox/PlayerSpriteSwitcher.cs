using UnityEngine;

// Menukar sprite pemain sesuai arah gerak (top-down).
// Pasang di root Player. Isi Visual (SpriteRenderer di child "Visual"), Front, Back, Side.
// Unity 2022.3 memakai rb.velocity (di Unity 6 ganti menjadi rb.linearVelocity).
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerSpriteSwitcher : MonoBehaviour
{
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private Sprite front;
    [SerializeField] private Sprite back;
    [SerializeField] private Sprite side; // gambar menghadap kanan

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (visual == null) visual = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (visual == null) return;

        Vector2 v = rb.velocity;
        if (v.sqrMagnitude < 0.01f) return; // diam: pertahankan arah terakhir

        if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
        {
            visual.sprite = side;
            visual.flipX = v.x < 0f;
        }
        else
        {
            visual.sprite = v.y > 0f ? back : front;
            visual.flipX = false;
        }
    }
}
