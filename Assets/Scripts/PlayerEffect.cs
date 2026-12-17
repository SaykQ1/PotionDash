using UnityEngine;

// A player can touch an object with one or more effects.
public abstract class PlayerEffect : MonoBehaviour
{
    protected void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
            return;

        PlayerEffect[] effects = GetComponents<PlayerEffect>();

        // Unity sends the same trigger to each effect. Only the first runs the array.
        if (effects[0] != this)
            return;

        foreach (PlayerEffect effect in effects)
        {
            if (effect.isActiveAndEnabled)
                effect.Apply(player);
        }
    }

    // Collectibles disappear. A reusable effect can skip this step.
    protected virtual void Apply(PlayerController player)
    {
        Destroy(gameObject);
    }
}
