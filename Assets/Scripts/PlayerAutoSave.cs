using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;

public class PlayerAutoSave : MonoBehaviour
{
    string path;
    Rigidbody2D rb;


    [Header("Debug / Testy")]
    [Tooltip("Zaznacz to, jeœli chcesz rêcznie ustawiæ gracza w edytorze i zignorowaæ zapis.")]
    public bool ignoreSaveOnStart = false;
    // --------------------------------------------------------

    [System.Serializable]
    public class SaveData
    {
        public Vector3 playerPosition;
        public string sceneName;
        public float elapsedTime;
    }

    void Start()
    {
        path = Application.persistentDataPath + "/save.json";
        rb = GetComponent<Rigidbody2D>();


        if (!ignoreSaveOnStart)
        {
            LoadProgress();
        }
    }

    void LoadProgress()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data.sceneName == SceneManager.GetActiveScene().name)
            {
                transform.position = data.playerPosition;
                if (rb != null) rb.position = data.playerPosition;

                if (GameTimer.Instance != null)
                {
                    GameTimer.Instance.SetTime(data.elapsedTime);
                }
            }
        }


        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, -10f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Ice"))
        {
            SaveData data = new SaveData();
            data.playerPosition = transform.position;
            data.sceneName = SceneManager.GetActiveScene().name;

            if (GameTimer.Instance != null)
            {
                data.elapsedTime = GameTimer.Instance.GetCurrentTime();
            }

            File.WriteAllText(path, JsonUtility.ToJson(data));
        }
    }
}