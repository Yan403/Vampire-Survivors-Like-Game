using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[CustomEditor(typeof(UICharacterSelector))]
public class UICharacterSelectorEditor : Editor
{
    UICharacterSelector selector;

    public override void OnInspectorGUI()
    {
        // Point to the UICharacterSelector when it's in the inspector so its variables can be accessed.
        selector = target as UICharacterSelector;

        // Draw the default inspector
        base.OnInspectorGUI();

        // Create a button in the inspector with the name, that creates the toggle templates when clicked.
        if (GUILayout.Button("Generate Selectable Characters"))
        {
            CreateTogglesForCharacterData();
        }
    }

    public void CreateTogglesForCharacterData()
    {
        // If the toggle template is not assigned, leave a warning and abort.
        if (!selector.toggleTemplate)
        {
            Debug.LogWarning("Please assign a Toggle Template for the UI Character Selector first.");
            return;
        }

        // Loop through all the children of the parent of the toggle template,
        // and deleting everything under it except the template.
        for (int i = selector.toggleTemplate.transform.parent.childCount - 1; i >= 0; i--)
        {
            Toggle togg = selector.toggleTemplate.transform.parent.GetChild(i).GetComponent<Toggle>();
            if (togg == selector.toggleTemplate) continue;
            Undo.DestroyObjectImmediate(togg.gameObject); // Record the action so we can undo.
        }

        // Record the changes made to the UICharacterSelector component as undoable and clears the toggle list.
        Undo.RecordObject(selector, "Updates to UICharacterSelector.");
        selector.selectableToggles.Clear();
        CharacterData[] characters = UICharacterSelector.GetAllCharacterDataAssets();

        // For every character data asset in the project, we create a toggle for them in the character selector.
        for (int i = 0; i < characters.Length; i++)
        {
            Toggle togg;
            if (i == 0)
            {
                togg = selector.toggleTemplate;
                Undo.RecordObject(togg, "Modifying the template.");
            }
            else
            {
                togg = Instantiate(selector.toggleTemplate, selector.toggleTemplate.transform.parent);
                Undo.RegisterCreatedObjectUndo(togg.gameObject, "Created a new toggle.");
            }

            // Finding the character name, icon and weapon icon to assign.
            Transform characterName = togg.transform.Find(selector.characterNamePath);
            if (characterName && characterName.TryGetComponent(out TextMeshProUGUI tmp))
            {
                tmp.text = togg.gameObject.name = characters[i].name;
            }

            Transform characterIcon = togg.transform.Find(selector.characterIconPath);
            if (characterIcon && characterIcon.TryGetComponent(out Image chrIcon))
                chrIcon.sprite = characters[i].icon;

            Transform weaponIcon = togg.transform.Find(selector.weaponIconPath);
            if (weaponIcon && weaponIcon.TryGetComponent(out Image wpnIcon))
                wpnIcon.sprite = characters[i].startingWeapon.Icon;

            selector.selectableToggles.Add(togg);

            // Remove all select events and add our own event that checks which character toggle was clicked.
            for (int j = 0; j < togg.onValueChanged.GetPersistentEventCount(); j++)
            {
                if (togg.onValueChanged.GetPersistentMethodName(j) == "Select")
                {
                    UnityEventTools.RemovePersistentListener(togg.onValueChanged, j);
                }
            }

            UnityEventTools.AddObjectPersistentListener(togg.onValueChanged, selector.Select, characters[i]);
        }

        // Registers the changes to be saved when done.
        EditorUtility.SetDirty(selector);
    }
}