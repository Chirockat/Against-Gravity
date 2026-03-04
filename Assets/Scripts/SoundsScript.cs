using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverClickSound : MonoBehaviour,
    IPointerEnterHandler,
    IPointerClickHandler
{
    private static AudioSource audioSource;
    private static AudioClip hoverSound;
    private static AudioClip clickSound;

    void Awake()
    {
        if (audioSource == null)
        {
            GameObject go = GameObject.Find("UIAudio");
            if (go == null)
            {
                Debug.LogError("UIAudio not found!");
                return;
            }

            audioSource = go.GetComponent<AudioSource>();
            hoverSound = Resources.Load<AudioClip>("SFX/UI/Hover_Sound");
            clickSound = Resources.Load<AudioClip>("SFX/UI/Click_Sound");
        }
    }

    // Zmień to w OnPointerEnter
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSound != null && AudioManager.Instance != null)
            AudioManager.Instance.sfxSource.PlayOneShot(hoverSound);
    }

// Zmień to w OnPointerClick
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null && AudioManager.Instance != null)
            AudioManager.Instance.sfxSource.PlayOneShot(clickSound);
    }
}