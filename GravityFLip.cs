using System.Collections;
using UnityEngine;

public class GravityFlipZone : MonoBehaviour
{
    bool canFlip = true;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            
            PlayerMovement playerMov = other.GetComponent<PlayerMovement>();
            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();

            if (playerRb != null && canFlip == true)
            {
                canFlip = false;
                FlipTimeout();
                playerRb.gravityScale *= -1;

                //Vector3 newScale = other.transform.localScale;
                //newScale.y *= -1;
                //other.transform.localScale = newScale;
                other.transform.eulerAngles = new Vector3(0, 0, (playerRb.gravityScale < 0f) ? 180f : 0f);
                
                if (playerMov != null)
                {
                    playerMov.jumpForce *= -1;
                }
            }
        }
    }

    IEnumerator FlipTimeout()
    {
        yield return new WaitForSeconds(0.5f);

        canFlip = true;
    }
}