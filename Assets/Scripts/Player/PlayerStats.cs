using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : EntityStats
{
    CharacterData characterData;
    public CharacterData.Stats BaseStats;
    [SerializeField]
    CharacterData.Stats ActualStats;

    public CharacterData.Stats Stats
    {
        get { return ActualStats; }
        set { ActualStats = value; }
    }

    public CharacterData.Stats Actual
    {
        get { return ActualStats; }
    }

    #region Current Stats Properties
    public float CurrentHealth
    {
        get { return health; }

        //If we try and set the current health, the UI interface
        //on the pause screen will also be updated
        set
        {
            //Check if the value has changed

            if (health != value)
            {
                health = value;
                UpdateHealthBar();
            }
        }
    }

    #endregion

    [Header("Visuals")]
    public ParticleSystem DamageEffect; //If damage is dealt
    public ParticleSystem BlockedEffect; //If armor completely blocks damage

    //Experience and level of the player
    [Header("Experience/Level")]
    public int Experience = 0;
    public int Level = 1;
    public int ExperienceCap;
    
    //Class for defining a level range and the corresponding experience cap increase for that range
    [System.Serializable]
    public class LevelRange
    {
        public int StartLevel;
        public int EndLevel;
        public int ExperienceCapIncrease;
    }

    //I-Frames
    [Header("I-Frames")]
    public float InvicibilityDuration;
    float InvicibilityTimer;
    bool IsInvicible;

    public List<LevelRange> LevelRanges;

    PlayerCollector Collector;
    PlayerInventory Inventory;

    [Header("UI")]
    public Image HealthBar;
    public Image ExpBar;
    public TMP_Text LevelText;
    void Awake()
    {
        characterData = UICharacterSelector.GetData();

        Inventory = GetComponent<PlayerInventory>();
        Collector = GetComponentInChildren<PlayerCollector>();

        //Assign the variables
        BaseStats = ActualStats = characterData.stats;
        Collector.SetRadius(ActualStats.Magnet);
        health = ActualStats.MaxHealth;
    }
    protected override void Start()
    {
        base.Start();

        //Adds the global buff if there is any
        if(UILevelSelector.globalBuff && !UILevelSelector.globalBuffAffectsPlayer)
        {
            ApplyBuff(UILevelSelector.globalBuff);
        }

        //Spawn the starting weapon
        Inventory.Add(characterData.startingWeapon);

        //Initialize the experience cap as the first experience cap increase
        ExperienceCap = LevelRanges[0].ExperienceCapIncrease;

        GameManager.Instance.AssignChosenCharacterUI(characterData);

        UpdateHealthBar();
        UpdateExpBar();
        UpdateLevelText();
    }
    protected override void Update()
    {
        base.Update();

        if(InvicibilityTimer > 0)
        {
            InvicibilityTimer -= Time.deltaTime;
        }
        //If the invicibility timer has reached 0, set the invicibility flag to false
        else if(IsInvicible)
        {
            IsInvicible = false;
        }

        Recover();
    }
    public override void RecalculateStats()
    {
        ActualStats = BaseStats;

        foreach(PlayerInventory.Slot s in Inventory.PassiveSlots)
        {
            Passive p = s.item as Passive;
            if(p)
            {
                ActualStats += p.GetBoosts();
            }
        }

        // Create a variable to store all the cumulative multiplier values.
        CharacterData.Stats multiplier = new CharacterData.Stats
        {
            MaxHealth = 1f,
            Recovery = 1f,
            Armor = 1f,
            MoveSpeed = 1f,
            Might = 1f,
            Area = 1f,
            Speed = 1f,
            Duration = 1f,
            Amount = 1,
            Cooldown = 1f,
            Luck = 1f,
            Growth = 1f,
            Greed = 1f,
            Curse = 1f,
            Magnet = 1f,
            Revival = 1,
        };

        // The new variable is used to store the final multiplier value.
        foreach (Buff b in activeBuffs)
        {
            BuffData.Stats bd = b.GetData();
            switch (bd.modifierType)
            {
                case BuffData.ModifierType.additive:
                    ActualStats += bd.playerModifier;
                    break;
                case BuffData.ModifierType.multiplicative:
                    multiplier *= bd.playerModifier;
                    break;
            }
        }

        // Apply the multipliers last.
        ActualStats *= multiplier;

        //Update the player's collector radius
        Collector.SetRadius(ActualStats.Magnet);
    }

    public void IncreaseExperience(int amount)
    {
        Experience += amount;

        LevelUpChecker();

        UpdateExpBar();
    }
    public void LevelUpChecker()
    {
        if (Experience >= ExperienceCap) //Increase level if experience is more then or equal to the required amount to level up
        {
            //Level up the player and deduct their experience
            Level++;
            Experience -= ExperienceCap;

            int ExperienceCapIncrease = 0;

            foreach (LevelRange range in LevelRanges)
            {
                if (Level >= range.StartLevel && Level <= range.EndLevel)
                {
                    ExperienceCapIncrease = range.ExperienceCapIncrease;
                    break;
                }
            }

            ExperienceCap += ExperienceCapIncrease;

            UpdateLevelText();
            
            GameManager.Instance.StartLevelUp();

            if(Experience >= ExperienceCap)
            {
                LevelUpChecker();
            }
        }
    }
    void UpdateExpBar()
    {
        //Update experience bar fill amount
        ExpBar.fillAmount = (float)Experience / ExperienceCap;
    }
    void UpdateLevelText()
    {
        //Update level text
        LevelText.text = "LV" + Level.ToString();
    }
    public override void RestoreHealth(float amount)
    {
        //Only heal the player if their current health is less than their maximum health
        if(CurrentHealth < ActualStats.MaxHealth)
        {
            CurrentHealth += amount;

            //Make sure that the player's health doesn't exceed their maximum health
            if(CurrentHealth > ActualStats.MaxHealth)
            {
                CurrentHealth = ActualStats.MaxHealth;
            }

            UpdateHealthBar();
        }
    }
    public override void TakeDamage(float dmg)
    {
        //If the player is not currently invicible, reduce health and start invicibility
        if(!IsInvicible)
        {
            //Take armor into account before dealing the damage
            dmg -= ActualStats.Armor;

            if(dmg > 0)
            {
                //Deal the damage
                CurrentHealth -= dmg;

                //If there is a damage effect assigned, play it
                if (DamageEffect)
                {
                    Destroy(Instantiate(DamageEffect, transform.position, Quaternion.identity), 5f);
                }

                if (CurrentHealth <= 0)
                {
                    Kill();
                }

                UpdateHealthBar();
            }
            else
            {
                //If there is a blocked effect assigned, play it
                if(BlockedEffect)
                {
                    Destroy(Instantiate(BlockedEffect, transform.position, Quaternion.identity), 5f);
                }
            }

            InvicibilityTimer = InvicibilityDuration;
            IsInvicible = true;
        }
    }
    public void UpdateHealthBar()
    {
        //Update the health bar
        HealthBar.fillAmount = CurrentHealth / ActualStats.MaxHealth;
    }
    public override void Kill()
    {
        if (!GameManager.Instance.isGameOver)
        {
            GameManager.Instance.AssignLevelReachedUI(Level);
            GameManager.Instance.GameOver();
        }
    }
    void Recover()
    {
        if(CurrentHealth < ActualStats.MaxHealth)
        {
            CurrentHealth += Stats.Recovery * Time.deltaTime;
            
            //Make sure the player's health doesn't exceed their maximum health
            if (CurrentHealth > ActualStats.MaxHealth)
            {
                CurrentHealth = ActualStats.MaxHealth;
            }

            UpdateHealthBar();
        }
    }
}
