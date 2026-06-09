using UnityEngine;

public class Spikes : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        var player = collision.GetComponent<MovementController>();
        if (player != null)
        {
            player.Respawn();
        }
    }
}
