using UnityEngine;

// Animasi jalan berbasis frame (4 frame per arah) untuk game top-down.
// Pasang di root Player. Isi Visual (SpriteRenderer di child "Visual") dan tiga array frame.
// Urutan frame: 0 = melangkah kiri, 1 = tegak, 2 = melangkah kanan, 3 = tegak.
// Unity 2022.3 memakai rb.velocity (di Unity 6 ganti menjadi rb.linearVelocity).
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerWalkAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private Sprite[] frontFrames = new Sprite[4];
    [SerializeField] private Sprite[] sideFrames = new Sprite[4];   // gambar menghadap kanan
    [SerializeField] private Sprite[] backFrames = new Sprite[4];
    [SerializeField] private float framesPerSecond = 8f;
    [SerializeField] private int idleFrame = 1;                     // frame tegak saat diam

    private enum Dir { Front, Side, Back }

    private Rigidbody2D rb;
    private Dir dir = Dir.Front;
    private bool facingLeft;
    private float timer;
    private int lastFrameIndex = -1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (visual == null) visual = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (visual == null) return;

        Vector2 v = rb.velocity;
        bool moving = v.sqrMagnitude > 0.01f;

        if (moving)
        {
            if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
            {
                dir = Dir.Side;
                facingLeft = v.x < 0f;
            }
            else
            {
                dir = v.y > 0f ? Dir.Back : Dir.Front;
            }

            timer += Time.deltaTime * framesPerSecond;
            if (timer > 1000f) timer = 0f;
        }
        else
        {
            timer = 0f; // mulai dari langkah pertama saat bergerak lagi
        }

        Sprite[] set = dir == Dir.Side ? sideFrames : (dir == Dir.Back ? backFrames : frontFrames);
        if (set == null || set.Length == 0) return;

        int index = moving
            ? Mathf.FloorToInt(timer) % set.Length
            : Mathf.Clamp(idleFrame, 0, set.Length - 1);

        // Suara langkah saat frame melangkah (frame 0 dan 2) baru muncul.
        if (moving && index != lastFrameIndex && (index == 0 || index == 2))
            AudioManager.Instance?.PlaySfx(Sfx.Footstep);
        lastFrameIndex = moving ? index : -1;

        if (set[index] != null) visual.sprite = set[index];
        visual.flipX = dir == Dir.Side && facingLeft;
    }
}
