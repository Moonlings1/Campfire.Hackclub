using UnityEngine;

public class GhostEffect : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color ghostColor;

    [Header("Fade Settings")]
    public float fadeSpeed = 5f;
    public Color ghostColorValue = new Color(0.5f, 0.5f, 1f, 0.5f);

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ghostColor = ghostColorValue;
        spriteRenderer.color = ghostColor;
    }

    void Update()
    {
        ghostColor.a -= fadeSpeed * Time.deltaTime;
        spriteRenderer.color = ghostColor;
        if (ghostColor.a <= 0)
        {
            Destroy(gameObject);
        }
    }
}