using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO; 

public class LevelEndSequence : MonoBehaviour
{
    [Header("Miejsca")]
    public Transform stopPoint;

    [Header("Czasy")]
    public float waitOnStart = 3f;
    public float waitOnEnd = 2f;

    [Header("Outro UI")]
    public GameObject outroPanel;
    public TextMeshProUGUI outroText;
    [TextArea] public string[] outroSlides;
    public string menuSceneName = "MainMenu";

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;
            PlayerMove playerScript = other.GetComponent<PlayerMove>();

            if (playerScript != null)
            {
                StartCoroutine(CutsceneRoutine(playerScript));
            }
        }
    }

    IEnumerator CutsceneRoutine(PlayerMove player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        // --- FAZA 1 ---
        player.isCutsceneMode = true;
        player.externalInputX = 0f;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(waitOnStart);

        // --- FAZA 2 ---
        player.externalInputX = 1f;

        while (player.transform.position.x < stopPoint.position.x)
        {
            yield return null;
        }

        // --- FAZA 3 ---
        player.externalInputX = 0f;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(waitOnEnd);

        // --- FAZA 4 ---
        yield return StartCoroutine(PlayOutroSlides());
    }

    IEnumerator PlayOutroSlides()
    {
        if (outroPanel != null) outroPanel.SetActive(true);

        foreach (string slideContent in outroSlides)
        {
            if (outroText != null) outroText.text = slideContent;
            yield return null;
            yield return new WaitUntil(() => Input.anyKeyDown);
        }

        // ---  CZYŒCIMY ZAPIS GRY ---
        Debug.Log("Gra ukoñczona. Usuwam zapis postêpu.");

        string savePath = Application.persistentDataPath + "/save.json";
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
        }



        // --------------------------------

        SceneManager.LoadScene(menuSceneName);
    }
}