// DATA CLASS: a normal C# class (NOT a MonoBehaviour).
// It only stores the data of one potion.
public class Potion
{
    // private fields
    private string name;
    private int healAmount;

    // constructor with parameters
    public Potion(string name, int healAmount)
    {
        this.name = name;
        this.healAmount = healAmount;
    }

    // properties (read only from outside)
    public string Name
    {
        get { return name; }
    }

    public int HealAmount
    {
        get { return healAmount; }
    }
}
