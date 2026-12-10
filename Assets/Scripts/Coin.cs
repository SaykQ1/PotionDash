using UnityEngine;

// A small coin. Collect all of them to win.
public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.AddCoin();
            Destroy(gameObject);
        }
    }
}
