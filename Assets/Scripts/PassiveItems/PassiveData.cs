using UnityEngine;

/// <summary>
/// Replacement for the PassiveItemScriptableObject class. The idea is we want to store all
/// passive item level data in one single object, instead of having multiple objects to store
/// a single passive item, which is what we would have had to do if we continued using
/// PassiveItemScriptableObject.
/// </summary>
[CreateAssetMenu(fileName = "Passive Data", menuName = "2D Top-Down Rogue-lite/Passive Data")]
public class PassiveData : ItemData
{
    public Passive.Modifier BaseStats;
    public Passive.Modifier[] Growth;

    public override Item.LevelData GetLevelData(int Level) 
    {
        if(Level <= 1)
        {
            return BaseStats;
        }

        //Pick the stats from the next level
        if(Level - 2 < Growth.Length)
        {
            return Growth[Level - 2];
        }

        //Return an empty value and a warning
        Debug.LogWarning(string.Format("Passive doesn't have its level up stats configured for Level {0}!", Level));
        return new Passive.Modifier();
    }
}
