using System;
using UnityEngine;

[Serializable]
public abstract class EnemyPrototype
{
    public string Name;
    public int Health;
    public float AttackPower;
    public Color TintColor;

    public abstract EnemyPrototype Clone();

    public override string ToString()
        => $"{Name} [HP={Health}, ATK={AttackPower}, Color={ColorUtility.ToHtmlStringRGB(TintColor)}]";
}

public class Goblin : EnemyPrototype
{
    public Goblin()
    {
        Name = "Goblin";
        Health = 100;
        AttackPower = 12f;
        TintColor = new Color(0.35f, 0.85f, 0.35f);
    }

    public override EnemyPrototype Clone()
    {
        return (EnemyPrototype)MemberwiseClone();
    }
}

public class Troll : EnemyPrototype
{
    public Troll()
    {
        Name = "Troll";
        Health = 240;
        AttackPower = 28f;
        TintColor = new Color(0.25f, 0.65f, 0.55f);
    }

    public override EnemyPrototype Clone()
    {
        return (EnemyPrototype)MemberwiseClone();
    }
}

public class Orc : EnemyPrototype
{
    public Orc()
    {
        Name = "Orc";
        Health = 170;
        AttackPower = 20f;
        TintColor = new Color(0.85f, 0.35f, 0.25f);
    }

    public override EnemyPrototype Clone()
    {
        return (EnemyPrototype)MemberwiseClone();
    }
}