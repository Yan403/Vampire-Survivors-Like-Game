using UnityEngine;

[CreateAssetMenu(fileName = "Weapon Data", menuName = "2D Top-Down Rogue-lite/Weapon Data")]
public class WeaponData : ItemData
{
    [HideInInspector]
    public string Behaviour;
    public Weapon.Stats BaseStats;
    public Weapon.Stats[] LinearGrowth;
    public Weapon.Stats[] RandomGrowth;
    
    //Gives us the stat growth / Description of the next level
    public override Item.LevelData GetLevelData(int Level)
    {
        if(Level <= 1)
        {
            return BaseStats;
        }

        //Pick the stats from the net level
        if(Level - 2 < LinearGrowth.Length)
        {
            return LinearGrowth[Level - 2];
        }

        //Otherwise, pick one of the stats from the random growth array.
        if(RandomGrowth.Length > 0)
        {
            return RandomGrowth[Random.Range(0, RandomGrowth.Length)];
        }

        //Return an empty value and a warning
        Debug.LogWarning(string.Format("Weapon doesn't have its level up stats configured for Level {0}!", Level));
        return new Weapon.Stats();
    }
}
