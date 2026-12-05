using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Mengendalikan scene menu utama: panel menu, pilih level, cara bermain, musik, dan pindah ke scene game.
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";

    [Header("Panel")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelPanel;
    [SerializeField] private GameObject howToPanel;

    [Header("Tampilan")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private RectTransform titleRect;

    [Header("Audio")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip clickSfx;
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.7f;

    private AudioSource source;
    private Vector2 titleBasePos;
    private bool loading;

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.volume = musicVolume;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        GameSession.PendingLevel = -1;
        if (titleRect != null) titleBasePos = titleRect.anchoredPosition;

        ShowMain();

        if (menuMusic != null)
        {
            source.clip = menuMusic;
            source.Play();
        }

        StartCoroutine(Fade(1f, 0f, 0.6f));
    }

    private void Update()
    {
        // Judul melayang pelan naik-turun.
        if (titleRect != null)
            titleRect.anchoredPosition = titleBasePos + new Vector2(0f, Mathf.Sin(Time.time * 1.6f) * 6f);

        // Tombol M: bisukan atau nyalakan suara.
        if (Input.GetKeyDown(KeyCode.M))
            AudioListener.volume = AudioListener.volume > 0.5f ? 0f : 1f;
    }

    public void PlayClick()
    {
        if (clickSfx != null) source.PlayOneShot(clickSfx, 0.8f);
    }

    public void ShowMain() { SetPanels(true, false, false); }
    public void ShowLevels() { SetPanels(false, true, false); }
    public void ShowHowTo() { SetPanels(false, false, true); }

    private void SetPanels(bool main, bool level, bool howTo)
    {
        if (mainPanel != null) mainPanel.SetActive(main);
        if (levelPanel != null) levelPanel.SetActive(level);
        if (howToPanel != null) howToPanel.SetActive(howTo);
    }

    public void PlayGame()
    {
        StartLevel(0);
    }

    // index 0 = Level 1, dst.
    public void StartLevel(int index)
    {
        if (loading) return;

        GameSession.PendingLevel = index;
        StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        loading = true;
        if (fadeImage != null) fadeImage.raycastTarget = true;

        float startVolume = source.volume;
        float t = 0f;
        const float duration = 0.4f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            SetFade(k);
            source.volume = Mathf.Lerp(startVolume, 0f, k);
            yield return null;
        }

        SceneManager.LoadScene(gameSceneName);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            SetFade(Mathf.Lerp(from, to, Mathf.Clamp01(t / duration)));
            yield return null;
        }
        SetFade(to);
        if (fadeImage != null) fadeImage.raycastTarget = false;
    }

    private void SetFade(float alpha)
    {
        if (fadeImage == null) return;
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
