using UnityEngine;

// Базовий клас Character
public class Character
{
    public string name;
    public int health;

    public Character(string name, int health)
    {
        this.name = name;
        this.health = health;
    }

    public virtual void ShowInfo()
    {
        Debug.Log($"[Character] Name: {name}, Health: {health} HP");
    }

    public virtual void Action()
    {
        Debug.Log($"{name} performs a basic action.");
    }
}

// Похідний клас Warrior
public class Warrior : Character
{
    public int strength;

    public Warrior(string name, int health, int strength) : base(name, health)
    {
        this.strength = strength;
    }

    public void Attack()
    {
        Debug.Log($"{name} swings a greatsword with strength {strength}!");
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log($"   -> Class: Warrior | Strength: {strength}");
    }

    public override void Action()
    {
        Debug.Log($"Warrior {name} attacks!");
    }
}

// Похідний клас Mage
public class Mage : Character
{
    public int mana;

    public Mage(string name, int health, int mana) : base(name, health)
    {
        this.mana = mana;
    }

    public void CastSpell()
    {
        Debug.Log($"{name} casts a fireball using {mana} mana!");
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log($"   -> Class: Mage | Mana: {mana}");
    }

    public override void Action()
    {
        Debug.Log($"Mage {name} casts a spell!");
    }
}

// Додаткове завдання: похідний клас Healer
public class Healer : Character
{
    public int healingPower;

    public Healer(string name, int health, int healingPower) : base(name, health)
    {
        this.healingPower = healingPower;
    }

    public void Heal()
    {
        Debug.Log($"{name}: Healing ally for +{healingPower} HP...");
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log($"   -> Class: Healer | Healing Power: {healingPower}");
    }

    public override void Action()
    {
        Debug.Log($"Healer {name} restores ally's health (+{healingPower} HP)!");
    }
}

public class Lab7_Inheritance : MonoBehaviour
{
    void Start()
    {
        // 1. Створення об'єктів похідних класів та виклик їхніх власних методів
        Warrior warrior = new Warrior("Arthur", 150, 35);
        Mage mage = new Mage("Merlin", 90, 120);
        Healer healer = new Healer("Lyra", 100, 45);

        Debug.Log("=== Інформація про персонажів (base.ShowInfo + override) ===");
        warrior.ShowInfo();
        mage.ShowInfo();
        healer.ShowInfo();

        Debug.Log("=== Унікальні методи похідних класів ===");
        warrior.Attack();
        mage.CastSpell();
        healer.Heal();

        // 2. Посилання типу базового класу на об'єкт похідного
        Character singleRef = new Warrior("Leonidas", 180, 40);
        singleRef.Action();

        // 3. Поліморфізм: масив Character[] із різними похідними об'єктами
        Character[] party = new Character[] { warrior, mage, healer };

        Debug.Log("=== Поліморфізм: виклик Action() у циклі foreach для Character[] ===");
        foreach (Character c in party)
        {
            c.Action();
        }
    }
}