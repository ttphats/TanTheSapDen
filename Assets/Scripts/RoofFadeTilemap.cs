using UnityEngine;
using UnityEngine.Tilemaps;

public class RoofFadeTilemap : MonoBehaviour
{
    [Header("Renderer của Tilemap mái nhà")]
    public TilemapRenderer roofRenderer;

    [Range(0f, 1f)]
    public float fadeAlpha = 0.3f;   // Độ mờ khi Player vào
    public float fadeSpeed = 5f;     // Tốc độ fade

    private float targetAlpha;
    private Color originalColor;

    void Start()
    {
        if (roofRenderer == null)
            roofRenderer = GetComponent<TilemapRenderer>();

        originalColor = roofRenderer.material.color;
        targetAlpha = originalColor.a;
    }

    void Update()
    {
        Color c = roofRenderer.material.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * fadeSpeed);
        roofRenderer.material.color = c;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetAlpha = fadeAlpha;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetAlpha = originalColor.a;
        }
    }
}
