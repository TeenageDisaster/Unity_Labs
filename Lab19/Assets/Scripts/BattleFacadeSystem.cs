using UnityEngine;

public class BattleAnimationSystem
{
    public void PlayIntroPose()
        => Debug.Log("   1. [BattleAnimation] Персонаж стає в бойову стійку");

    public void PlayAttackSlash()
        => Debug.Log("   1. [BattleAnimation] Відтворено анімацію удару мечем");

    public void PlayVictoryPose()
        => Debug.Log("   1. [BattleAnimation] Відтворено анімацію перемоги");
}

public class BattleAudioSystem
{
    public void PlayBattleHorn()
        => Debug.Log("   2. [BattleAudio] Пролунав бойовий горн, увімкнено бойовий саундтрек");

    public void PlaySwordHitSfx()
        => Debug.Log("   2. [BattleAudio] Звуковий ефект влучання клинка (SFX_Hit)");

    public void PlayVictoryFanfare()
        => Debug.Log("   2. [BattleAudio] Пролунали фанфари перемоги");
}

public class DamageCalculatorSystem
{
    public float CalculateAttackDamage(float baseDamage, float critMultiplier)
    {
        float total = baseDamage * critMultiplier;
        Debug.Log($"   3. [DamageCalculator] Розрахунок шкоди: {baseDamage} x {critMultiplier:F1} = {total} HP");
        return total;
    }
}

public class BattleUISystem
{
    public void ShowBattleHud(string enemyName, float enemyHp)
        => Debug.Log($"   4. [BattleUI] Показано шкалу здоров'я ворога '{enemyName}' ({enemyHp} HP)");

    public void UpdateEnemyHp(string enemyName, float remainingHp)
        => Debug.Log($"   4. [BattleUI] Оновлено HP ворога '{enemyName}': залишилось {remainingHp} HP");

    public void ShowVictorySummary(int rewardGold)
        => Debug.Log($"   4. [BattleUI] Відкрито вікно нагороди: +{rewardGold} золота");
}

public class BattleFacade
{
    private readonly BattleAnimationSystem animationSystem = new BattleAnimationSystem();
    private readonly BattleAudioSystem audioSystem = new BattleAudioSystem();
    private readonly DamageCalculatorSystem damageSystem = new DamageCalculatorSystem();
    private readonly BattleUISystem uiSystem = new BattleUISystem();

    private string currentEnemy = "Темний Лицар";
    private float enemyHp = 100f;

    public void StartBattle(string enemyName = "Темний Лицар", float startHp = 100f)
    {
        currentEnemy = enemyName;
        enemyHp = startHp;
        Debug.Log($"=== [BattleFacade.StartBattle] Початок бою з '{currentEnemy}' ===");
        animationSystem.PlayIntroPose();
        audioSystem.PlayBattleHorn();
        uiSystem.ShowBattleHud(currentEnemy, enemyHp);
    }

    public void PerformPlayerAttack()
    {
        Debug.Log("=== [BattleFacade.PerformPlayerAttack] Виконання атаки через фасад ===");
        animationSystem.PlayAttackSlash();
        audioSystem.PlaySwordHitSfx();
        float dmg = damageSystem.CalculateAttackDamage(25f, 1.5f);
        enemyHp = Mathf.Max(0f, enemyHp - dmg);
        uiSystem.UpdateEnemyHp(currentEnemy, enemyHp);
    }

    public void EndBattle()
    {
        Debug.Log($"=== [BattleFacade.EndBattle] Завершення бою з '{currentEnemy}' ===");
        animationSystem.PlayVictoryPose();
        audioSystem.PlayVictoryFanfare();
        uiSystem.ShowVictorySummary(150);
    }
}