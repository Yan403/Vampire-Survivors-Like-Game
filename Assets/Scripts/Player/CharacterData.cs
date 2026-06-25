using System.Security.Cryptography;
using UnityEngine;

[CreateAssetMenu(fileName = "Character Data", menuName = "2D Top-Down Rogue-lite/CharacterData")]
public class CharacterData : ScriptableObject
{
    [SerializeField]
    Sprite Icon;
    public Sprite icon { get => Icon; private set => Icon = value; }

    public RuntimeAnimatorController Controller;

    [SerializeField]
    string Name;
    public new string name { get => Name; private set => Name = value; }
    
    [SerializeField]
    string fullName;
    public string FullName { get => fullName; private set => fullName = value; } 
    
    [SerializeField]
    [TextArea]
    string characterDescription;
    public string CharacterDescription { get => characterDescription; private set => characterDescription = value; } 

    [SerializeField]
    WeaponData StartingWeapon;
    public WeaponData startingWeapon { get => StartingWeapon; private set => StartingWeapon = value; }

    [System.Serializable]
    public struct Stats
    {
        public float MaxHealth, Recovery, Armor;
        [Range(-1, 10)] public float MoveSpeed, Might, Area;
        [Range(-1, 5)] public float Speed, Duration;
        [Range(-1, 10)] public int Amount;
        [Range(-1, 1)] public float Cooldown;
        [Min(-1)] public float Luck, Growth, Greed, Curse;
        public float Magnet;
        public int Revival;

        public static Stats operator +(Stats s1, Stats s2)
        {
            s1.MaxHealth += s2.MaxHealth;
            s1.Recovery += s2.Recovery;
            s1.MoveSpeed += s2.MoveSpeed;
            s1.Armor += s1.Armor;
            s1.Might += s2.Might;
            s1.Area += s2.Area;
            s1.Speed += s2.Speed;
            s1.Duration += s2.Duration;
            s1.Amount += s2.Amount;
            s1.Cooldown += s2.Cooldown;
            s1.Luck += s2.Luck;
            s1.Growth += s2.Growth;
            s1.Greed += s2.Greed;
            s1.Curse += s2.Curse;
            s1.Magnet += s2.Magnet;
            return s1;
        }
        public static Stats operator *(Stats s1, Stats s2)
        {
            s1.MaxHealth *= s2.MaxHealth;
            s1.Recovery *= s2.Recovery;
            s1.MoveSpeed *= s2.MoveSpeed;
            s1.Armor *= s1.Armor;
            s1.Might *= s2.Might;
            s1.Area *= s2.Area;
            s1.Speed *= s2.Speed;
            s1.Duration *= s2.Duration;
            s1.Amount *= s2.Amount;
            s1.Cooldown *= s2.Cooldown;
            s1.Luck *= s2.Luck;
            s1.Growth *= s2.Growth;
            s1.Greed *= s2.Greed;
            s1.Curse *= s2.Curse;
            s1.Magnet *= s2.Magnet;
            return s1;
        }
    }
    public Stats stats = new Stats
    {
        MaxHealth = 100,
        MoveSpeed = 1,
        Might = 1,
        Amount = 0,
        Area = 1,
        Speed = 1,
        Duration = 1,
        Cooldown = 1,
        Luck = 1,
        Greed = 1,
        Growth = 1,
        Curse = 1
    };
}
