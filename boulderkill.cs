using UnityEngine;

public class boulderkill : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Boulder"))
        {
            other.gameObject.SetActive(false);
        }
    }
}
