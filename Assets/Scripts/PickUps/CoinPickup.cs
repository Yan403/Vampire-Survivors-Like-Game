using UnityEngine;

public class CoinPickup : PickUp
{
    PlayerCollector collector;
    public int coins = 1;

    protected override void OnDestroy()
    {
        base.OnDestroy();

        //Retrieve the PlayerCollector component from the player who picked up this object
        //Add coins to their total
        if(Target != null)
        {
            collector = Target.GetComponentInChildren<PlayerCollector>();
            if(collector != null)
            {
                collector.AddCoins(coins);
            }
        }
    }
}
