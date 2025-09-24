using UnityEngine;

public class ObstacleCollision : MonoBehaviour
{
    public GameOverManager gameOverManager;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            gameOverManager.TriggerGameOver();
        }
    }
}
