using UnityEngine;
using UnityEngine.InputSystem; // Korzystamy z nowego systemu sterowania
using UnityEngine.SceneManagement; // Potrzebne do zmiany scen

public class EscToMenu : MonoBehaviour
{
    void Update()
    {
        // Sprawdzamy czy kliknięto Escape
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Ładujemy scenę menu
            SceneManager.LoadScene("Main_Menu"); 
        }
    }
}