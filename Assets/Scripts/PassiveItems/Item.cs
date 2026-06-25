using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Base class for both the Passive and the Weapon classes. Is is primarily intended
/// to handle weapon evolution, as we want both weapons and passives to be evolve-able
/// </summary>
public class Item : MonoBehaviour
{
    public int CurrentLevel = 1, MaxLevel = 1;
    [HideInInspector]
    public ItemData Data;
    protected ItemData.Evolution[] EvolutionData;
    protected PlayerInventory Inventory;
    protected PlayerStats owner;
    public PlayerStats Owner { get { return owner; } }

    [System.Serializable]
    public class LevelData
    {
        public string Name, Description;
    }
    public virtual void Initialize(ItemData Data)
    {
        MaxLevel = Data.MaxLevel;

        //Store the evolution data as we have to track whether
        //all the catalysts are in the inventory so we can evolve.
        EvolutionData = Data.EvolutionData;

        //We have to find a better way to reference the player inventory
        //in the future, as this is inefficient.
        Inventory = FindAnyObjectByType<PlayerInventory>();

        owner = FindAnyObjectByType<PlayerStats>();
    }

    public virtual ItemData.Evolution[] CanEvolve(int levelUpAmount = 1)
    {
        List<ItemData.Evolution> PossibleEvolutions = new();

        //Check each listed evolution and whether it is in
        //the inventory
        foreach (ItemData.Evolution E in EvolutionData)
        {
            if(CanEvolve(E, levelUpAmount))
            {
                PossibleEvolutions.Add(E);
            }
        }

        return PossibleEvolutions.ToArray();
    }

    //Checks if a specific evolution is possible
    public virtual bool CanEvolve(ItemData.Evolution evolution, int LevelUpAmount = 1)
    {
        //Cannot evolve if the item hasn't reached the level to evolve.
        if(evolution.EvolutionLevel > CurrentLevel + LevelUpAmount)
        {
            Debug.LogWarning(string.Format("Evolution failed. Current level {0}, evolution level {1}", CurrentLevel, evolution.EvolutionLevel));
            return false;
        }

        //Checks to see if all the catalysts are in the inventory
        foreach(ItemData.Evolution.Config c in evolution.Catalysts)
        {
            Item item = Inventory.Get(c.ItemType);
            if(!item || item.CurrentLevel < c.Level)
            {
                Debug.LogWarning(string.Format("Evolution failed. Missing {0}", c.ItemType.name));
                return false;
            }
        }

        return true;
    }

    //Attempt evolution will spawn a new weapon for the character, and remove all
    //the weapons that are supposed to be consumed.
    public virtual bool AttemptEvolution(ItemData.Evolution EvolutionData, int LevelUpAmount = 1, bool updateUI = true)
    {
        if (!CanEvolve(EvolutionData, LevelUpAmount))
        {
            return false;
        }

        //Should we consume passives / weapons?
        bool ConsumesPassives = (EvolutionData.consumes & ItemData.Evolution.Consumption.Passives) > 0;
        bool ConsumesWeapons = (EvolutionData.consumes & ItemData.Evolution.Consumption.Weapons) > 0;

        //Loop through all the catalysts and check if we should consume them.
        foreach(ItemData.Evolution.Config c in EvolutionData.Catalysts)
        {
            if(c.ItemType is PassiveData && ConsumesPassives)
            {
                Inventory.Remove(c.ItemType, true);
            }

            if(c.ItemType is WeaponData && ConsumesWeapons)
            {
                Inventory.Remove(c.ItemType, true);
            }
        }

        //Should we consume ourselves as well?
        if(this is Passive && ConsumesPassives)
        {
            Inventory.Remove((this as Passive).Data, true);
        }
        else if(this is Weapon && ConsumesWeapons)
        {
            Inventory.Remove((this as Weapon).Data, true);
        }

        //Add new weapon onto our inventory
        Inventory.Add(EvolutionData.Outcome.ItemType, updateUI);

        return true;
    }
    public virtual bool CanLevelUp()
    {
        return CurrentLevel <= MaxLevel;
    }

    //Whenever an item levels up, attempt to make it evolve
    public virtual bool DoLevelUp(bool updateUI = true)
    {
        if(EvolutionData == null)
        {
            return true;
        }

        //Tries to evolve into every listed evolution of this weapon,
        //if the weapon's evolution condition is levelling up.
        foreach(ItemData.Evolution e in EvolutionData)
        {
            if(e.condition == ItemData.Evolution.Condition.Auto)
            {
                AttemptEvolution(e, 1, updateUI);
            }
        }

        return true;
    }

    //What effects you receive on equipping an item
    public virtual void OnEquip() { }

    //What effects are removed on unequipping an item
    public virtual void OnUnequip() { }
}
