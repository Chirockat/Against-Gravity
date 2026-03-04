using UnityEngine;

public class GravityZone : MonoBehaviour
{
    [Header("Ustawienia Grawitacji")]
    [Tooltip("Domyœlna to zazwyczaj 1. Tutaj wpisz np. 2.5 lub 3 dla ciê¿kiego poziomu")]
    public float heavyGravity = 2.0f;

    // Zapamiêtujemy, jaka by³a grawitacja przed wejœciem, ¿eby j¹ przywróciæ
    private float defaultGravity = 1.0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Zapamiêtaj obecn¹ (normaln¹) grawitacjê
                defaultGravity = rb.gravityScale;

                // Ustaw now¹, ciê¿k¹ grawitacjê
                rb.gravityScale = heavyGravity;
                Debug.Log("Weszliœmy w strefê grawitacji! Nowa si³a: " + heavyGravity);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Przywróæ star¹ grawitacjê po wyjœciu ze strefy
                rb.gravityScale = defaultGravity;
                Debug.Log("Opuszczono strefê grawitacji. Powrót do: " + defaultGravity);
            }
        }
    }
}