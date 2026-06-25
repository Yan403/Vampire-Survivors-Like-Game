using System.Linq;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(WeaponData))]
public class WeaponDataEditor : Editor
{
    WeaponData weaponData;
    string[] WeaponSubtypes;
    int SelectedWeaponSubtype;

    void OnEnable()
    {
        //Cache the weapon data value
        weaponData = (WeaponData)target;

        //Retrieve all the weapon subtypes and cache it
        System.Type BaseType = typeof(Weapon);
        List<System.Type> SubTypes = System.AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => BaseType.IsAssignableFrom(p) && p != BaseType)
            .ToList();

        //Add a none option in front
        List<string> SubTypesString = SubTypes.Select(t => t.Name).ToList();
        SubTypesString.Insert(0, "None");
        WeaponSubtypes = SubTypesString.ToArray();

        //Ensure that we are using the correct weapon subtype
        SelectedWeaponSubtype = Mathf.Max(0, Array.IndexOf(WeaponSubtypes, weaponData.Behaviour));
    }
    public override void OnInspectorGUI()
    {
        //Draw a dropdown in the inspector
        SelectedWeaponSubtype = EditorGUILayout.Popup("Behaviour", Mathf.Max(0, SelectedWeaponSubtype), WeaponSubtypes);

        if(SelectedWeaponSubtype > 0)
        {
            //Updates the behaviour field
            weaponData.Behaviour = WeaponSubtypes[SelectedWeaponSubtype].ToString();
            EditorUtility.SetDirty(weaponData); //Marks the object to save
            DrawDefaultInspector(); //Draw the default inspector elements
        }
    }
}
