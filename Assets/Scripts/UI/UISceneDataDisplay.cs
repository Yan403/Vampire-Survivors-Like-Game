using System;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISceneDataDisplay : UIPropertyDisplay
{
    public UILevelSelector levelSelector;
    TextMeshProUGUI extraStageInfo;
    public override object GetReadObject()
    {
        if (levelSelector && UILevelSelector.selectedLevel >= 0)
            return levelSelector.levels[UILevelSelector.selectedLevel];
        return new UILevelSelector.SceneData();
    }

    public override void UpdateFields()
    {
        // Get a reference to both Text objects to render stat names and stat values.
        if (!propertyNames)
        {
            propertyNames = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        }
        if (!propertyValues)
        {
            propertyValues = transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        }
        if (!extraStageInfo)
        {
            extraStageInfo = transform.GetChild(2).GetComponent<TextMeshProUGUI>();
        }

        // Get the strings for all the properties.
        StringBuilder[] allStats = GetProperties(
            BindingFlags.Public | BindingFlags.Instance,
            "UILevelSelector+SceneData"
        );

        // Extract the user and enemy stat modifiers.
        UILevelSelector.SceneData dat = (UILevelSelector.SceneData)GetReadObject();

        if (dat == null)
        {
            Debug.LogWarning("SceneData é nulo!");
            return;
        }

        allStats[0].AppendLine("Move Speed").AppendLine("Gold Bonus").AppendLine("Luck Bonus").AppendLine("XP Bonus").AppendLine("Enemy Health");

        // Add the other bonuses.
        Type characterDataStats = typeof(CharacterData.Stats);

        // Verifica se os campos existem antes de processar
        FieldInfo moveSpeedField = characterDataStats.GetField("MoveSpeed");
        FieldInfo greedField = characterDataStats.GetField("Greed");
        FieldInfo luckField = characterDataStats.GetField("Luck");
        FieldInfo growthField = characterDataStats.GetField("Growth");

        if (moveSpeedField != null) ProcessValue(dat.playerModifier.MoveSpeed, allStats[1], moveSpeedField);
        if (greedField != null) ProcessValue(dat.playerModifier.Greed, allStats[1], greedField);
        if (luckField != null) ProcessValue(dat.playerModifier.Luck, allStats[1], luckField);
        if (growthField != null) ProcessValue(dat.playerModifier.Growth, allStats[1], growthField);

        Type enemyStats = typeof(EnemyStats.Stats);
        FieldInfo maxHealthField = enemyStats.GetField("maxHealth");
        if (maxHealthField != null) ProcessValue(dat.enemyModifier.maxHealth, allStats[1], maxHealthField);

        // Updates the fields with the strings we built.
        if (propertyNames)
        {
            propertyNames.text = allStats[0].ToString();
        }
        if (propertyValues)
        {
            propertyValues.text = allStats[1].ToString();
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(propertyNames.rectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(propertyValues.rectTransform);
        Canvas.ForceUpdateCanvases();
    }

    protected override bool IsFieldShown(FieldInfo field)
    {
        switch (field.Name)
        {
            default:
                return false;
            case "timeLimit":
            case "clockSpeed":
            case "MoveSpeed":
            case "Greed":
            case "Luck":
            case "Growth":
            case "maxHealth":
                return true;
        }
    }

    protected override StringBuilder ProcessName(string name, StringBuilder output, FieldInfo field)
    {
        if (field.Name == "extraNotes") return output;
        return base.ProcessName(name, output, field);
    }

    protected override StringBuilder ProcessValue(object value, StringBuilder output, FieldInfo field)
    {
        float fval;
        float percentage;

        switch (field.Name)
        {
            case "timeLimit":
                fval = value is int ? (int)value : (float)value;
                if (fval == 0)
                {
                    output.Append(DASH).Append('\n');
                }
                else
                {
                    string minutes = Mathf.FloorToInt(fval / 60).ToString();
                    string seconds = (fval % 60).ToString();
                    if (fval % 60 < 10)
                    {
                        seconds += "0";
                    }
                    output.Append(minutes).Append(":").Append(seconds).Append('\n');
                }
                return output;

            case "clockSpeed":
                fval = value is int ? (int)value : (float)value;
                output.Append(fval).Append("x").Append('\n');
                return output;

            case "maxHealth":
            case "MoveSpeed":
            case "Greed":
            case "Luck":
            case "Growth":
                fval = value is int ? (int)value : (float)value;
                percentage = Mathf.Round(fval * 100);

                if (Mathf.Approximately(percentage, 0))
                {
                    output.Append(DASH).Append('\n');
                }
                else
                {
                    if (percentage > 0)
                        output.Append('+');
                    output.Append(percentage).Append('%').Append('\n');
                }
                return output;

            case "extraNotes":
                if (value == null) return output;
                string msg = value.ToString();
                extraStageInfo.text = string.IsNullOrEmpty(msg) ? DASH : msg;
                return output;
        }

        return base.ProcessValue(value, output, field);
    }

    void Reset()
    {
        levelSelector = FindAnyObjectByType<UILevelSelector>();
    }
}