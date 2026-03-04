using UnityEngine;

public class CameraGridSnap : MonoBehaviour
{
    [Header("Œledzenie")]
    public Transform player;
    public float transitionSpeed = 40f;

    [Header("Wymiary Pokoju")]
    public Vector2 roomSize = new Vector2(18f, 10f); // Rozmiar jednego "ekranu"

    [Header("Opcje")]
    public Vector2 offset = Vector2.zero; // Przesuniêcie siatki

    [Header("Wizualizacja w Edytorze")] 
    public bool showFullGrid = true;    // Czy pokazywaæ ca³¹ siatkê?
    public int gridColumns = 3;         // Ile pokoi w poziomie (np. 1 œrodek, 1 lewo, 1 prawo)
    public int gridRows = 20;           // Ile pokoi w pionie (wysokoœæ wie¿y)
    public Vector2 gridOrigin = Vector2.zero; 

    private Vector3 _targetPos;

    void Start()
    {
        if (player != null)
        {
            Vector3 startPos = CalculateTargetPosition();
            transform.position = startPos;
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        _targetPos = CalculateTargetPosition();
        transform.position = Vector3.MoveTowards(transform.position, _targetPos, transitionSpeed * Time.deltaTime);
    }

    private Vector3 CalculateTargetPosition()
    {
        float targetX = Mathf.Round((player.position.x - offset.x) / roomSize.x) * roomSize.x + offset.x;
        float targetY = Mathf.Round((player.position.y - offset.y) / roomSize.y) * roomSize.y + offset.y;

        return new Vector3(targetX, targetY, transform.position.z);
    }

    // --- RYSOWANIE SIATKI (GIZMOS) ---
    private void OnDrawGizmos()
    {
        // 1. Rysowanie AKTUALNEGO pokoju (na jasno ¿ó³to)
        Gizmos.color = Color.yellow;
        Vector3 currentRoomCenter = transform.position;

        // W trybie Play pokazujemy cel, w trybie Edit obecn¹ pozycjê kamery
        if (Application.isPlaying && player != null)
        {
            currentRoomCenter = _targetPos;
        }
        else
        {
            // Wyrównanie do siatki w trybie edycji
            float gridX = Mathf.Round((transform.position.x - offset.x) / roomSize.x) * roomSize.x + offset.x;
            float gridY = Mathf.Round((transform.position.y - offset.y) / roomSize.y) * roomSize.y + offset.y;
            currentRoomCenter = new Vector3(gridX, gridY, 0);
        }

        Gizmos.DrawWireCube(currentRoomCenter, new Vector3(roomSize.x, roomSize.y, 1));

        // 2. Rysowanie CA£EJ MAPY (na ciemniejszy kolor)
        if (showFullGrid)
        {
            Gizmos.color = new Color(1, 1, 0, 0.2f); // Przezroczysty ¿ó³ty

            // Pêtla od do³u do góry (Rows)
            for (int y = 0; y < gridRows; y++)
            {
                // Pêtla od lewej do prawej (Cols)
                // Robimy przesuniêcie o po³owê, ¿eby gridColumns=3 oznacza³o: -1, 0, 1
                int startX = -(gridColumns / 2);

                for (int x = 0; x < gridColumns; x++)
                {
                    int currentXIndex = startX + x;

                    // Obliczamy œrodek danego pokoju w siatce
                    Vector3 roomCenter = new Vector3(
                        (currentXIndex * roomSize.x) + offset.x + gridOrigin.x,
                        (y * roomSize.y) + offset.y + gridOrigin.y,
                        0
                    );

                    // Rysujemy ramkê
                    Gizmos.DrawWireCube(roomCenter, new Vector3(roomSize.x, roomSize.y, 1));
                }
            }
        }
    }
}