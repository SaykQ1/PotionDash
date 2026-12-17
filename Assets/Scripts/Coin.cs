public class Coin : PlayerEffect
{
    protected override void Apply(PlayerController player)
    {
        player.AddCoin();
        base.Apply(player);
    }
}
