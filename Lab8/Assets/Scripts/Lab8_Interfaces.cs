using System;
using System.Collections.Generic;
using UnityEngine;

// 1. Інтерфейс IDamageable
public interface IDamageable
{
    void TakeDamage(int amount);
}

public class Player : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log($"[Player] Player lost {amount} HP!");
    }
}

public class Enemy : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log($"[Enemy] Enemy took {amount} damage!");
    }
}

public class Boss : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log($"[Boss] Boss took {amount} damage and Boss enraged!");
    }
}

// 2. Абстрактний клас Weapon та похідні класи Sword і Bow
public abstract class Weapon
{
    public string name;

    public Weapon(string name)
    {
        this.name = name;
    }

    public void ShowInfo()
    {
        Debug.Log($"[Weapon Info] Name: {name}");
    }

    public abstract void Attack();
}

public class Sword : Weapon
{
    public Sword(string name) : base(name) { }

    public override void Attack()
    {
        Debug.Log($"[{name}] Swing sword!");
    }
}

public class Bow : Weapon
{
    public Bow(string name) : base(name) { }

    public override void Attack()
    {
        Debug.Log($"[{name}] Shoot arrow!");
    }
}

// 3. Додаткове завдання: IMovable, IAttackable та клас Character
public interface IMovable
{
    void Move();
}

public interface IAttackable
{
    void Attack();
}

public class Character : IMovable, IAttackable
{
    public string characterName;

    public Character(string characterName)
    {
        this.characterName = characterName;
    }

    public void Move()
    {
        Debug.Log($"[Character] {characterName} moves across the arena.");
    }

    public void Attack()
    {
        Debug.Log($"[Character] {characterName} attacks a target!");
    }
}

// 4. Самостійна робота: IInteractable (Door, Chest, NPC) та абстрактний Shape (Circle, Rectangle)
public interface IInteractable
{
    void Interact();
}

public class Door : IInteractable
{
    public void Interact()
    {
        Debug.Log("[Door] You opened the heavy wooden door.");
    }
}

public class Chest : IInteractable
{
    public void Interact()
    {
        Debug.Log("[Chest] You opened the treasure chest and found coins!");
    }
}

public class NPC : IInteractable
{
    public string npcName;

    public NPC(string npcName)
    {
        this.npcName = npcName;
    }

    public void Interact()
    {
        Debug.Log($"[NPC] You approach {npcName}.");
    }

    public void Talk()
    {
        Debug.Log($"[NPC - {npcName}] \"Greetings, traveler! Beware the dungeon boss ahead.\"");
    }
}

public abstract class Shape
{
    public abstract double GetArea();
}

public class Circle : Shape
{
    public double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

public class Rectangle : Shape
{
    public double width;
    public double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

public class Lab8_Interfaces : MonoBehaviour
{
    void Start()
    {
        // 1. Поліморфізм через інтерфейс IDamageable
        List<IDamageable> damageables = new List<IDamageable>
        {
            new Player(),
            new Enemy(),
            new Boss()
        };

        Debug.Log("=== 1. IDamageable (List<IDamageable>) ===");
        foreach (IDamageable target in damageables)
        {
            target.TakeDamage(25);
        }

        // 2. Поліморфізм через абстрактний клас Weapon
        Weapon[] weapons = new Weapon[]
        {
            new Sword("Iron Greatsword"),
            new Bow("Elven Longbow")
        };

        Debug.Log("=== 2. Weapon (Weapon[] -> ShowInfo & Attack) ===");
        foreach (Weapon w in weapons)
        {
            w.ShowInfo();
            w.Attack();
        }

        // 3. Додаткове завдання: IMovable та IAttackable у класі Character
        Debug.Log("=== 3. Bonus: Character (IMovable + IAttackable) ===");
        Character hero = new Character("Kael");
        hero.Move();
        hero.Attack();

        // 4. Самостійна робота: IInteractable та Shape[]
        Debug.Log("=== 4. Independent Work: IInteractable (Door, Chest, NPC) ===");
        Door door = new Door();
        Chest chest = new Chest();
        NPC merchant = new NPC("Elder Thorne");

        List<IInteractable> interactables = new List<IInteractable> { door, chest, merchant };
        foreach (IInteractable item in interactables)
        {
            item.Interact();
        }
        merchant.Talk();

        Debug.Log("=== 5. Independent Work: Shape[] (Circle, Rectangle) ===");
        Shape[] shapes = new Shape[]
        {
            new Circle(5.0),
            new Rectangle(6.0, 4.5)
        };

        foreach (Shape s in shapes)
        {
            Debug.Log($"[{s.GetType().Name}] Area = {s.GetArea():F2}");
        }
    }
}