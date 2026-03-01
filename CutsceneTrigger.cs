using UnityEngine;
using UnityEngine.Playables;


public class CutsceneTrigger : MonoBehaviour
    
{
    public PlayableDirector timelineDirector;
    public GameObject player;
    private PlayerMovement playerMovement;
    private bool hasTriggered = false;
    public BouldrFOllow boulder;

    void Start()
    {
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;

            if (playerMovement != null)
            {
                playerMovement.isCutscenePlaying = true;
            }

            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            timelineDirector.Play();
        }
    }
    public void EnablePlayerMovement()
    {
        if (playerMovement != null)
        {
            playerMovement.isCutscenePlaying = false;
        }
    }
}