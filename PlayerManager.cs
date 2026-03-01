using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerManager : MonoBehaviour
{
    public Vector3 checkpointPos;
    public RectTransform fadePanel;

    [Header("Transition Settings")]
    public float slideDuration = 0.3f;
    public float blackScreenHoldTime = 0.5f;

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private Vector2 offScreenPos;
    private Vector2 centerPos;

    void Start()
    {
        checkpointPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();

     
        centerPos = Vector2.zero;
        offScreenPos = new Vector2(Screen.width + 100, 0); 

        fadePanel.anchoredPosition = offScreenPos;
    }

    public void UpdateCheckpoint(Vector3 newPos)
    {
        checkpointPos = newPos;
    }

    public void RespawnPlayer()
    {
        StartCoroutine(SlidingDeathSequence());
    }

    private IEnumerator SlidingDeathSequence()
    {
        movement.isCutscenePlaying = true;

        float timer = 0;
        Vector2 startPos = offScreenPos;
        Vector2 endPos = centerPos;

        while (timer < slideDuration)
        {
            timer += Time.deltaTime;
            fadePanel.anchoredPosition = Vector2.Lerp(startPos, endPos, timer / slideDuration);
            yield return null;
        }
        fadePanel.anchoredPosition = centerPos;
        yield return new WaitForSeconds(blackScreenHoldTime);
        transform.position = checkpointPos;
        rb.linearVelocity = Vector2.zero;
        if (rb.gravityScale < 0)
        {
            rb.gravityScale *= -1;
            Vector3 newScale = transform.localScale;
            newScale.y *= -1;
            transform.localScale = newScale;
            movement.jumpForce = Mathf.Abs(movement.jumpForce);
        }

        timer = 0;
        startPos = centerPos;
        endPos = new Vector2(-Screen.width - 100, 0); 

        while (timer < slideDuration)
        {
            timer += Time.deltaTime;
            fadePanel.anchoredPosition = Vector2.Lerp(startPos, endPos, timer / slideDuration);
            yield return null;
        }
        fadePanel.anchoredPosition = offScreenPos;
        movement.isCutscenePlaying = false;
    }
}