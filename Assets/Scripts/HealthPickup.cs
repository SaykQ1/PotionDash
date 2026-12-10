using UnityEngine;

// INCREASES the value: picking it up gives health back.
public class HealthPickup : MonoBehaviour
{
    [SerializeField] private string potionName = "Small Potion";
    [SerializeField] private int healAmount = 20;

    // object of our data class
    private Potion potion;

    private void Start()
    {
        // here we create an object with "new"
        potion = new Potion(potionName, healAmount);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Health = player.Health + potion.HealAmount; // the guard stops it at maxHealth
            Debug.Log("Picked up " + potion.Name + "! Health: " + player.Health);
            Destroy(gameObject); // the potion disappears
        }
    }
}
