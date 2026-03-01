using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    public LevelComplete levelManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected in 2D!");
            levelManager.CompleteLevel();
        }
    }
}