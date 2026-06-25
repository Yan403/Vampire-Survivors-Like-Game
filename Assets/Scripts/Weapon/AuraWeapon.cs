using UnityEngine;

public class AuraWeapon : Weapon
{
    protected Aura CurrentAura;

    //Update is called once per frame
    protected override void Update()
    {
       
    }
    public override void OnEquip()
    {
        //Try to replace the aura the weapon has with a new one.
        if (CurrentStats.AuraPrefab)
        {
            if (CurrentAura) Destroy(CurrentAura);

            CurrentAura = Instantiate(CurrentStats.AuraPrefab, transform);
            CurrentAura.weapon = this;
            CurrentAura.Owner = Owner;

            // 🔥 Define a escala baseada na área atual (CurrentStats.Area)
            float area = GetArea();
            CurrentAura.transform.localScale = new Vector3(area, area, area);
        }
    }
    public override void OnUnequip()
    {
        if(CurrentAura)
        {
            Destroy(CurrentAura);
        }
    }
    public override bool DoLevelUp(bool updateUI = true)
    {
        if(!base.DoLevelUp(updateUI))
        {
            return false;
        }

        //Ensure that the aura is refreshed if a different aura is assigned for a higher level. 
        OnEquip();

        //If there is an aura attached to this weapon, we update the aura.
        if(CurrentAura)
        {
            CurrentAura.transform.localScale = new Vector3(CurrentStats.Area, CurrentStats.Area, CurrentStats.Area);
        }

        return true;
    }
}
