using System;
using UnityEngine;

[Serializable]
public class ArtifactPrototype
{
    public string ArtifactName;
    public string Category; // Меч, Щит, Зілля
    public int PowerValue;
    public int[] EnchantmentSlots; // Масив для демонстрації поверхневої vs глибокої копії

    public ArtifactPrototype(string name, string category, int power, int[] slots = null)
    {
        ArtifactName = name;
        Category = category;
        PowerValue = power;
        EnchantmentSlots = slots ?? new int[] { 1 };
    }

    // Копіювання через код Clone() (глибоке клонування масиву слотів)
    public ArtifactPrototype Clone()
    {
        var copy = (ArtifactPrototype)MemberwiseClone();
        if (EnchantmentSlots != null)
            copy.EnchantmentSlots = (int[])EnchantmentSlots.Clone();
        return copy;
    }

    public override string ToString()
    {
        string slotsText = EnchantmentSlots != null ? string.Join(",", EnchantmentSlots) : "none";
        return $"{ArtifactName} ({Category}, Power={PowerValue}, Slots=[{slotsText}])";
    }
}

[CreateAssetMenu(fileName = "ArtifactPrototypeSO", menuName = "Lab20/Artifact Prototype SO")]
public class ArtifactPrototypeSO : ScriptableObject
{
    public string artifactName = "Артефакт_Прототип";
    public string category = "Реліквія";
    public int basePower = 30;
    public Color glowColor = new Color(0.95f, 0.75f, 0.2f);

    // Створює окрему runtime-копію ScriptableObject, не зачіпаючи асет-прототип
    public ArtifactPrototypeSO CloneInstance(string customSuffix = "_Clone")
    {
        ArtifactPrototypeSO clone = Instantiate(this);
        clone.name = $"{artifactName}{customSuffix}";
        clone.artifactName = $"{artifactName}{customSuffix}";
        return clone;
    }
}