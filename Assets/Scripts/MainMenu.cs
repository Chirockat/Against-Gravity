using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;
using TMPro; // DODANO: Potrzebne do obsługi TextMeshPro

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;
    public GameObject confirmPanel;

    [Header("Intro Settings")] // NOWA SEKCJA
    public GameObject introPanel;       // Czarny panel, który stworzymy
    public TextMeshProUGUI introText;   // Tekst na panelu
    [TextArea] public string[] introSlides; // Treść slajdów wpisywana w Inspectorze
    private int currentSlideIndex = 0;  // Licznik slajdów
    private bool isIntroActive = false; // Czy intro właśnie trwa?

    [Header("Audio UI")]
    public Toggle musicToggle;
    public Slider musicVolumeSlider;
    public Toggle sfxToggle;
    public Slider sfxVolumeSlider;

    private string savePath;

    void Awake()
    {
        savePath = Application.persistentDataPath + "/save.json";
    }

    void Start()
    {
        OpenMainMenu();
        // Ukrywamy panel intro na starcie, dla pewności
        if (introPanel) introPanel.SetActive(false);

        if (AudioManager.Instance != null)
        {
            if (musicToggle) musicToggle.SetIsOnWithoutNotify(!AudioManager.Instance.musicSource.mute);
            if (musicVolumeSlider) musicVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.musicSource.volume);
            if (sfxToggle) sfxToggle.SetIsOnWithoutNotify(!AudioManager.Instance.sfxSource.mute);
            if (sfxVolumeSlider) sfxVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.sfxSource.volume);
        }
    }

    // NOWE: Obsługa pomijania slajdów w Update
    void Update()
    {
        if (isIntroActive && Input.anyKeyDown)
        {
            ShowNextSlide();
        }
    }

    public void NewGame()
    {
        if (File.Exists(savePath))
        {
            if (mainMenuPanel) mainMenuPanel.SetActive(false);
            if (confirmPanel) confirmPanel.SetActive(true);
        }
        else
        {
            ConfirmNewGame();
        }
    }

    // ZMODYFIKOWANE: Zamiast ładować grę, czyści dane i odpala Intro
    public void ConfirmNewGame()
    {
        // 1. Czyścimy zapisy
        PlayerPrefs.DeleteAll();
        if (File.Exists(savePath)) File.Delete(savePath);
        

        // 2. Zamiast LoadScene, uruchamiamy Intro
        StartIntroSequence();
    }

    // NOWE: Funkcja inicjująca intro
    private void StartIntroSequence()
    {
        // Wyłączamy inne panele
        if (confirmPanel) confirmPanel.SetActive(false);
        if (mainMenuPanel) mainMenuPanel.SetActive(false);

        // Włączamy panel intro
        if (introPanel)
        {
            introPanel.SetActive(true);
            isIntroActive = true;
            currentSlideIndex = 0;
            UpdateIntroText();
        }
        else
        {
            // Zabezpieczenie: jak zapomnisz przypisać panel, gra się włączy normalnie
            LoadLevel1();
        }
    }

    // NOWE: Przełączanie slajdów
    private void ShowNextSlide()
    {
        currentSlideIndex++;
        if (currentSlideIndex < introSlides.Length)
        {
            UpdateIntroText();
        }
        else
        {
            // Koniec slajdów -> Właściwe ładowanie gry
            LoadLevel1();
        }
    }

    private void UpdateIntroText()
    {
        if (introText != null && introSlides.Length > currentSlideIndex)
        {
            introText.text = introSlides[currentSlideIndex];
        }
    }

    // NOWE: Wydzielona funkcja do ładowania poziomu
    private void LoadLevel1()
    {
        if (GameTimer.Instance != null) GameTimer.Instance.StartTimer();
        SceneManager.LoadScene("Level_1");
    }

    public void ContinueGame()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveDataBasic data = JsonUtility.FromJson<SaveDataBasic>(json);

            if (GameTimer.Instance != null) GameTimer.Instance.ResumeTimer();
            SceneManager.LoadScene(data.sceneName);
        }
        else
        {
            SceneManager.LoadScene("Level_1");
        }
    }

    [System.Serializable]
    private class SaveDataBasic { public string sceneName; }

    public void OpenSettings()
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (optionsPanel) optionsPanel.SetActive(true);
    }

    public void OpenMainMenu()
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
        if (optionsPanel) optionsPanel.SetActive(false);
        if (confirmPanel) confirmPanel.SetActive(false);
        if (introPanel) introPanel.SetActive(false); // Upewniamy się, że intro znika przy powrocie
    }

    public void OnMusicToggleChanged(bool val) { if (AudioManager.Instance) AudioManager.Instance.SetMusicEnabled(val); }
    public void OnMusicVolumeChanged(float val) { if (AudioManager.Instance) AudioManager.Instance.SetMusicVolume(val); }
    public void OnSfxToggleChanged(bool val) { if (AudioManager.Instance) AudioManager.Instance.SetSfxEnabled(val); }
    public void OnSfxVolumeChanged(float val) { if (AudioManager.Instance) AudioManager.Instance.SetSfxVolume(val); }
    public void QuitGame() { Application.Quit(); }
}