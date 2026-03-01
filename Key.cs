using UnityEngine;

public class KeySpawnItem : MonoBehaviour
{
    public GameObject platformToSpawn;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (platformToSpawn != null)
            {
                platformToSpawn.SetActive(true);
            }
            Destroy(gameObject);
        }
    }
}