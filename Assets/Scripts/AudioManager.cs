using UnityEngine;

public class AudioManager : MonoBehaviour {
    public static AudioManager Instance;
    
    [Header("Sources")]
    public AudioSource musicSource; 
    public AudioSource sfxSource; 

    [Header("SFX Clips")]
    public AudioClip jumpSound;
    public AudioClip bounceSound;
    public AudioClip slideSound;
    public AudioSource sfxSource2;
    public AudioClip clickSound; 

    void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        } else { 
            Destroy(gameObject); 
        }
    }

    void LoadSettings() {
        // Wczytujemy głośność (domyślnie 1.0)
        float mVol = PlayerPrefs.GetFloat("MusicVol", 0.1f);
        float sVol = PlayerPrefs.GetFloat("SfxVol", 1f);
        
        musicSource.volume = mVol;
        sfxSource.volume = sVol;

        // Wczytujemy stan wyciszenia (0 = gra, 1 = wyciszone)
        // Musimy to ustawić, inaczej mute zawsze będzie FALSE po starcie
        musicSource.mute = PlayerPrefs.GetInt("MusicMuted", 0) == 1;
        sfxSource.mute = PlayerPrefs.GetInt("SfxMuted", 0) == 1;

        if (!musicSource.mute) musicSource.Play();
    }

    // --- FUNKCJE DLA UI (DYNAMIC) ---
    public void SetMusicEnabled(bool isOn) { 
        musicSource.mute = !isOn; 
        PlayerPrefs.SetInt("MusicMuted", isOn ? 0 : 1); 
    }
    
    public void SetMusicVolume(float value) { 
        musicSource.volume = value; 
        PlayerPrefs.SetFloat("MusicVol", value); 
    }

    public void SetSfxEnabled(bool isOn) { 
        sfxSource.mute = !isOn; 
        PlayerPrefs.SetInt("SfxMuted", isOn ? 0 : 1); 
    }
    
    public void SetSfxVolume(float value) { 
        sfxSource.volume = value; 
        PlayerPrefs.SetFloat("SfxVol", value); 
    }

    // --- FUNKCJE DO ODGRYWANIA ---
    public void PlayJump() { if(jumpSound) sfxSource.PlayOneShot(jumpSound); }
    
    public void PlayBounce(float volume = 1f) { 
        if(bounceSound) sfxSource.PlayOneShot(bounceSound, volume); 
    }
    public void PlaySlide() { 
        if (slideSound && !sfxSource.isPlaying) {
            sfxSource.clip = slideSound;
            sfxSource.volume = 1f; // 1f to maksymalna głośność w Unity
            sfxSource.loop = true; 
            sfxSource.Play(); 
        }
    }

    public void StopSlide() {
        // Jeśli aktualnie gra dźwięk ślizgania, wyłączamy go
        if (sfxSource.clip == slideSound && sfxSource.isPlaying) {
            sfxSource.Stop();
            sfxSource.clip = null;
            sfxSource.loop = false;
        }
    }
    
    // NAPRAWIONE: Teraz puszcza konkretny klip przypisany do kliknięcia
    public void PlayClick() { 
        if(clickSound) sfxSource.PlayOneShot(clickSound); 
    } 
}