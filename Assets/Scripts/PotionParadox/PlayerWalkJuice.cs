using UnityEngine;

// Animasi "hidup" tanpa frame gambar baru: melompat kecil (bob), goyang, dan squash saat berjalan,
// plus napas halus saat diam. Pasang di child "Visual" (yang memegang SpriteRenderer), bukan di root Player.
public class PlayerWalkJuice : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;          // Rigidbody2D di root Player (otomatis dicari)
    [SerializeField] private float bobHeight = 0.05f;   // tinggi lompatan kecil
    [SerializeField] private float bobSpeed = 12f;      // kecepatan langkah
    [SerializeField] private float tiltDegrees = 4f;    // goyang kiri-kanan
    [SerializeField] private float squash = 0.06f;      // peregangan badan
    [SerializeField] private float smoothing = 10f;     // kehalusan awal/akhir gerak

    private Vector3 baseLocalPos;
    private float phase;
    private float moveAmount;

    private void Awake()
    {
        baseLocalPos = transform.localPosition;
        if (body == null) body = GetComponentInParent<Rigidbody2D>();
    }

    private void Update()
    {
        // Unity 2022.3 memakai velocity (di Unity 6 ganti menjadi linearVelocity).
        bool moving = body != null && body.velocity.sqrMagnitude > 0.01f;
        moveAmount = Mathf.MoveTowards(moveAmount, moving ? 1f : 0f, smoothing * Time.deltaTime);

        phase += Time.deltaTime * bobSpeed * moveAmount;
        float s = Mathf.Sin(phase);
        float k = Mathf.Abs(s) * moveAmount;
        float idle = Mathf.Sin(Time.time * 2.5f) * 0.012f * (1f - moveAmount);

        transform.localPosition = baseLocalPos + new Vector3(0f, k * bobHeight, 0f);
        transform.localRotation = Quaternion.Euler(0f, 0f, s * tiltDegrees * moveAmount);
        transform.localScale = new Vector3(1f - squash * 0.5f * k, 1f + squash * k + idle, 1f);
    }
}
