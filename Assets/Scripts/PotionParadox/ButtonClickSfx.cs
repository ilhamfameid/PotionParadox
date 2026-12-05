using UnityEngine;
using UnityEngine.UI;

// Memutar suara klik saat tombol ditekan. Dipasang otomatis oleh menu Potion Paradox > Setup Audio.
[RequireComponent(typeof(Button))]
public class ButtonClickSfx : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(PlayClick);
    }

    private void PlayClick()
    {
        AudioManager.Instance?.PlaySfx(Sfx.Click);
    }
}
