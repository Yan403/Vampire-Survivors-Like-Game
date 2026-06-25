using UnityEngine;

/// <summary>
/// Base class for all weapons / passive items. The base class is used so that both WeaponData
/// and PassiveItemData are able to be used interchangeably if required
/// </summary>
public abstract class ItemData : ScriptableObject
{
    public Sprite Icon;
    public int MaxLevel;

    [System.Serializable]
    public struct Evolution
    {
        public string Name;
        public enum Condition { Auto, TreasureChest }
        public Condition condition;

        [System.Flags]
        public enum Consumption { Passives = 1, Weapons = 2 }
        public Consumption consumes;

        public int EvolutionLevel;
        public Config[] Catalysts;
        public Config Outcome;

        [System.Serializable]
        public struct Config
        {
            public ItemData ItemType;
            public int Level;
        }
    }

    public Evolution[] EvolutionData;

    public abstract Item.LevelData GetLevelData(int Level);
}
