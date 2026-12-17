using UnityEngine;

// DECREASES the value: an enemy walks back and forth in a corridor.
// Touching it takes health away.
public class Enemy : PlayerEffect
{
    [SerializeField] private int damage = 25;
    [SerializeField] private float speed = 2f;
    [SerializeField] private Vector3 direction = Vector3.right; // which way it walks
    [SerializeField] private float distance = 4f;               // how far it walks

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // PingPong goes 0 -> distance -> 0 -> distance ... again and again
        float offset = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPosition + direction * offset;
    }

    protected override void Apply(PlayerController player)
    {
        player.Health -= damage;
        Debug.Log("Enemy hit! Health: " + player.Health);
    }
}
