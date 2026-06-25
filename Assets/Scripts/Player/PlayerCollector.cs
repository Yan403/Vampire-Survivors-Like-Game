using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class PlayerCollector : MonoBehaviour
{
    PlayerStats Player;
    CircleCollider2D Detector;
    public float PullSpeed;

    public delegate void OnCoinCollected();
    public OnCoinCollected onCoinCollected;

    float coins;
    void Start()
    {
        Player = GetComponentInParent<PlayerStats>();
        coins = 0;
    }
    public void SetRadius(float r)
    {
        if(!Detector)
        {
            Detector = GetComponent<CircleCollider2D>();
            Detector.radius = r;
        }
    }
    public float GetCoins()
    {
        return coins;
    }
    
    //Updates coins Display and information
    public float AddCoins(float amount)
    {
        coins += amount;
        onCoinCollected();
        return coins;
    }

    //Saves the collected coins to the save file
    public void SaveCoinsToStash()
    {
        SaveManager.LastLoadedGameData.coins += coins;
        coins = 0;
        SaveManager.Save();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        //Check if the other Game Object is a pickup
        if (col.TryGetComponent(out PickUp p))
        {
            p.Collect(Player, PullSpeed);
        }
    }
}
