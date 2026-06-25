using UnityEngine;

/// <summary>
/// A class that takes a PassiveData and is used to increment a player's
/// stats when received
/// </summary>
public class Passive : Item
{
    [SerializeField] CharacterData.Stats CurrentBoosts;

    [System.Serializable]
    public class Modifier: LevelData
    {
        public CharacterData.Stats Boosts;
    }
    
    //For dynamically created passives, call initialize to set everything up
    public virtual void Initialize(PassiveData data)
    {
        base.Initialize(data);
        this.Data = data;
        CurrentBoosts = data.BaseStats.Boosts;
    }
    public virtual CharacterData.Stats GetBoosts()
    {
        return CurrentBoosts;
    }

    //Levels up the weapon by 1, and calculates the corresponding stats
    public override bool DoLevelUp(bool updateUI = true)
    {
        base.DoLevelUp(updateUI);

        //Prevent level up if we are already at max level
        if(!CanLevelUp())
        {
            Debug.LogWarning(string.Format("Cannot level up {0} to Level {1}, max level of {2} already reached.", name, CurrentLevel, Data.MaxLevel));
            return false;
        }

        //Otherwise, add stats of the next level to our weapon
        CurrentBoosts += ((Modifier)Data.GetLevelData(++CurrentLevel)).Boosts;
        return true;
    }
}
