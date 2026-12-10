using UnityEngine;

// MAIN CHARACTER: the cube the player moves with WASD / arrow keys.
public class PlayerController : MonoBehaviour
{
    // values we set in the Inspector
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int startHealth = 100;
    [SerializeField] private int coinsToWin = 93;

    // PROTECTED VALUE
    private int health;

    private int coins;
    private Rigidbody rb;

    // property with a guard: health is never below 0 and never above maxHealth
    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > maxHealth)
            {
                health = maxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    // calculated properties (get only)
    public bool IsAlive
    {
        get { return health > 0; }
    }

    public bool HasWon
    {
        get { return coins >= coinsToWin; }
    }

    // start values (a MonoBehaviour has no constructor)
    private void Start()
    {
        Health = startHealth;
        coins = 0;
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // the player stops when the game is over or won
        if (!IsAlive || HasWon)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float x = Input.GetAxis("Horizontal"); // A/D or left/right arrows
        float z = Input.GetAxis("Vertical");   // W/S or up/down arrows

        // we move with the Rigidbody, so the walls can stop us
        Vector3 move = new Vector3(x, 0f, z);
        rb.linearVelocity = move * moveSpeed;
    }

    // called by Coin.cs
    public void AddCoin()
    {
        coins = coins + 1;
    }

    // simple text on the screen
    private void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 20, 400, 40), "Health: " + Health + " / " + maxHealth);
        GUI.Label(new Rect(20, 60, 400, 40), "Coins: " + coins + " / " + coinsToWin);

        if (!IsAlive)
        {
            GUI.Label(new Rect(20, 100, 400, 40), "GAME OVER");
        }
        else if (HasWon)
        {
            GUI.Label(new Rect(20, 100, 400, 40), "YOU WIN!");
        }
    }
}
