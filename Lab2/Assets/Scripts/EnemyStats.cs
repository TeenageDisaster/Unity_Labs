using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public string enemyName = "Orc";
    public int attackPower = 25;
    public int attackBonus = 0;
    public int health = 120;
    public float moveSpeed = 3.5f;

    void Start()
    {
        // Арифметичне обчислення шкоди, що наноситься гравцю
        int totalDamage = attackPower + attackBonus;

        // Основне повідомлення згідно із завданням
        Debug.Log("Enemy " + enemyName + " deals " + totalDamage + " damage");

        // Додатковий вивід стану ворога
        Debug.Log("Enemy status -> Name: " + enemyName + ", HP: " + health + ", Speed: " + moveSpeed + ", Damage: " + totalDamage);
    }
}