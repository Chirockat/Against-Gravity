using UnityEngine;
using UnityEngine.SceneManagement; // To jest wymagane do zmiany scen!

public class LevelMove : MonoBehaviour
{
    [Tooltip("Level_1")]
    public string sceneToLoad; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sprawdzamy, czy obiekt, który wszedł w strefę, to Gracz
        if (other.CompareTag("Player"))
        {
            Debug.Log("Przełączanie sceny na: " + sceneToLoad);
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}