using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour {
    public static GameTimer Instance;
    
    private float currentTime = 0f;
    private bool isRunning = false;
    public TextMeshProUGUI timerText; 

    void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Timer nie znika po zmianie sceny
        } else {
            Destroy(gameObject);
        }
    }

    void Update() {
        if (isRunning) {
            currentTime += Time.deltaTime;
            UpdateUI();
        }
    }

    void UpdateUI() {
        if (timerText != null) {
            // Obliczamy godziny, minuty i sekundy
            int hours = Mathf.FloorToInt(currentTime / 3600);
            int minutes = Mathf.FloorToInt((currentTime % 3600) / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);

            // Formatujemy tekst na 00:00:00
            timerText.text = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);

            
        }
    }

    public void StartTimer() {
        currentTime = 0f;
        isRunning = true;
    }

    public void StopTimer() {
        isRunning = false;
    }

    public void ResumeTimer() {
        isRunning = true;
    }

    public float GetCurrentTime() {
        return currentTime;
    }

    public void SetTime(float savedTime) {
        currentTime = savedTime;
        UpdateUI();
    }
}