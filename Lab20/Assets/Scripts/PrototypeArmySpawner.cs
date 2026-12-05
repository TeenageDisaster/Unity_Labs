using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PrototypeArmySpawner : MonoBehaviour
{
    [Header("Префаб-прототип для Instantiate()")]
    public GameObject enemyPrefabPrototype;

    [Header("ScriptableObject-прототип (опціонально)")]
    public ArtifactPrototypeSO scriptableArtifactPrototype;

    private readonly List<EnemyPrototype> armyPrototypes = new List<EnemyPrototype>();
    private readonly List<EnemyPrototype> spawnedArmyClones = new List<EnemyPrototype>();
    private int spawnCounter;

    private void Start()
    {
        // 1. Базові прототипи та клонування через Clone()
        var baseGoblin = new Goblin();
        var baseTroll = new Troll();
        var baseOrc = new Orc();

        armyPrototypes.Add(baseGoblin);
        armyPrototypes.Add(baseTroll);
        armyPrototypes.Add(baseOrc);

        Debug.Log("=== [Крок 1] Генерація армії клонуванням прототипів (Clone()) ===");
        foreach (var proto in armyPrototypes)
        {
            EnemyPrototype clone = proto.Clone();
            clone.Name = $"{proto.Name}_Клон_{++spawnCounter}";
            clone.Health += 25; // Модифікація клону без зміни прототипу
            spawnedArmyClones.Add(clone);
            Debug.Log($"   Прототип: {proto}  --->  Клон: {clone}");
        }

        // 2. Артефакти (Меч, Щит, Зілля) через Clone()
        Debug.Log("=== [Крок 2] Клонування артефактів із базових шаблонів ===");
        var swordProto = new ArtifactPrototype("Клинок Світанку", "Меч", 40, new int[] { 101 });
        var shieldProto = new ArtifactPrototype("Бастіон Титанів", "Щит", 55, new int[] { 202 });
        var potionProto = new ArtifactPrototype("Еліксир Життя", "Зілля", 75, new int[] { 303 });

        ArtifactPrototype swordEliteClone = swordProto.Clone();
        swordEliteClone.ArtifactName = "Клинок Світанку [Загартований]";
        swordEliteClone.PowerValue += 15;
        swordEliteClone.EnchantmentSlots[0] = 999;

        Debug.Log($"   Шаблон меча: {swordProto}");
        Debug.Log($"   Клон меча:   {swordEliteClone}");
        Debug.Log($"   Шаблон щита: {shieldProto.Clone()} | Шаблон зілля: {potionProto.Clone()}");

        // 3. ScriptableObject-прототип
        ArtifactPrototypeSO soSource = scriptableArtifactPrototype != null
            ? scriptableArtifactPrototype
            : ScriptableObject.CreateInstance<ArtifactPrototypeSO>();
        soSource.artifactName = "Руна Прототипу";
        soSource.basePower = 50;

        ArtifactPrototypeSO soClone = soSource.CloneInstance("_RuntimeCopy");
        soClone.basePower = 85;
        Debug.Log($"=== [ScriptableObject] Оригінал power={soSource.basePower}, Клон '{soClone.artifactName}' power={soClone.basePower} ===");

        // 4. Клонування у сцені через Instantiate() з модифікацією кольору та розміру
        SpawnSceneClone(new Vector3(-2.5f, 0f, 0f), new Color(1.0f, 0.85f, 0.2f), new Vector3(0.8f, 0.8f, 0.8f), 10);
        SpawnSceneClone(new Vector3(2.5f, 0f, 0f), new Color(0.85f, 0.25f, 0.85f), new Vector3(1.25f, 1.35f, 1.25f), 50);

        Debug.Log("[Lab20 Controls] Space — створити ще один модифікований клон через Instantiate() та Clone().");
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            EnemyPrototype baseProto = armyPrototypes[spawnCounter % armyPrototypes.Count];
            EnemyPrototype codeClone = baseProto.Clone();
            codeClone.Name = $"{baseProto.Name}_WaveClone_{++spawnCounter}";
            codeClone.Health += 10;

            Color randomTint = new Color(
                Random.Range(0.25f, 1.0f),
                Random.Range(0.25f, 1.0f),
                Random.Range(0.25f, 1.0f)
            );
            float scaleMod = Random.Range(0.75f, 1.3f);
            Vector3 pos = new Vector3(Random.Range(-3.5f, 3.5f), 0f, Random.Range(-1.5f, 1.5f));

            SpawnSceneClone(pos, randomTint, new Vector3(scaleMod, scaleMod, scaleMod), 15);
            Debug.Log($"[Spawn Clone] Створено копію: {codeClone} у позиції {pos:F1}");
        }
    }

    private void SpawnSceneClone(Vector3 position, Color modifiedColor, Vector3 scaleMod, int bonusHp)
    {
        GameObject cloneObj;
        if (enemyPrefabPrototype != null)
        {
            cloneObj = Instantiate(enemyPrefabPrototype, position, Quaternion.identity);
        }
        else
        {
            cloneObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            cloneObj.transform.position = position;
        }

        cloneObj.name = $"EnemyClone_{++spawnCounter}";
        var marker = cloneObj.GetComponent<PrototypeClonedMarker>();
        if (marker == null)
            marker = cloneObj.AddComponent<PrototypeClonedMarker>();

        marker.prototypeLabel = cloneObj.name;
        marker.health = 100;
        marker.attackPower = 15f;
        marker.ApplyCloneModification(modifiedColor, scaleMod, bonusHp);
    }
}