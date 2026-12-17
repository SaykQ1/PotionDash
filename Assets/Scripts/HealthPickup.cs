using UnityEngine;

// INCREASES the value: picking it up gives health back.
public class HealthPickup : PlayerEffect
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

    protected override void Apply(PlayerController player)
    {
        player.Health += potion.HealAmount;
        Debug.Log("Picked up " + potion.Name + "! Health: " + player.Health);
        base.Apply(player);
    }
}
