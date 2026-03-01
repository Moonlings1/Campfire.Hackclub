using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("CheckPoint");
            other.GetComponent<PlayerManager>().UpdateCheckpoint(transform.position);
        }
    }
}