using System;
using UnityEngine;

// 현재 전투에 등장한 몬스터의 계산 완료된 스냅샷.
// 원본 ScriptableObject(MonsterDefinition)는 변경하지 않는다.
public class EnemySnapshot
{
    public MonsterDefinition Definition;
    public string Name;
    public int MaxHp;
    public int Attack;
    public int Defense;
    public long GoldReward;
    public int ExpReward;
    public int LampReward;
    public bool IsBoss;
}

public class StageManager
{
    private readonly GameData data;
    private readonly MonsterCatalog catalog;
    public event Action Changed;

    public int CurrentStage => data.currentStage;
    public int KillCount => data.stageKillCount;
    public bool BossUnlocked => data.bossUnlocked;
    public bool BossChallengeRequested => data.bossChallengeRequested;
    public int RequiredKills => GetStageConfig().killsToUnlockBoss;

    public StageManager(GameData data, MonsterCatalog catalog)
    {
        this.data = data ?? throw new ArgumentNullException(nameof(data));
        this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    private StageDefinition GetStageConfig()
    {
        StageDefinition stage = catalog.GetStageDefinition(Math.Max(1, data.currentStage));
        if (stage == null)
            throw new InvalidOperationException("MonsterCatalog에 현재 스테이지 이하의 StageDefinition이 없습니다. Stage 1부터 등록하세요.");
        return stage;
    }

    public EnemySnapshot CreateEnemy()
    {
        int stageNumber = Math.Max(1, data.currentStage);
        StageDefinition stage = GetStageConfig();
        bool boss = data.bossUnlocked && data.bossChallengeRequested;

        MonsterDefinition monster = boss ? stage.bossMonster : stage.GetRandomNormalMonster();
        if (monster == null)
            throw new InvalidOperationException($"Stage {stageNumber}: {(boss ? "Boss Monster" : "Normal Monsters")} 설정이 비어 있습니다.");

        // 같은 몬스터 원본이라도 높은 스테이지에서 더 강해지도록 성장률 적용.
        // 배율은 임시 값이며, 실제 밸런싱 시 조정해야 한다.
        return new EnemySnapshot
        {
            Definition = monster,
            Name = monster.displayName,
            MaxHp = ScaleInt(Math.Max(1, monster.maxHp), 1.20, stageNumber),
            Attack = ScaleInt(monster.attack, 1.12, stageNumber),
            Defense = ScaleInt(monster.defense, 1.08, stageNumber),
            GoldReward = ScaleLong(monster.goldReward, 1.15, stageNumber),
            ExpReward = ScaleInt(monster.expReward, 1.10, stageNumber),
            LampReward = UnityEngine.Random.value < monster.lampDropChance ? monster.lampReward : 0,
            IsBoss = boss
        };
    }

    private static int ScaleInt(int baseValue, double factor, int stageNumber)
    {
        double result = baseValue * Math.Pow(factor, Math.Max(0, stageNumber - 1));
        return (int)Math.Min(int.MaxValue, Math.Max(0, Math.Round(result)));
    }

    private static long ScaleLong(long baseValue, double factor, int stageNumber)
    {
        double result = baseValue * Math.Pow(factor, Math.Max(0, stageNumber - 1));
        return (long)Math.Min(long.MaxValue, Math.Max(0, Math.Round(result)));
    }

    public void OnEnemyDefeated(EnemySnapshot enemy)
    {
        if (enemy.IsBoss)
        {
            data.currentStage++;
            data.stageKillCount = 0;
            data.bossUnlocked = false;
            data.bossChallengeRequested = false;
        }
        else if (!data.bossUnlocked)
        {
            data.stageKillCount++;
            if (data.stageKillCount >= RequiredKills)
            {
                data.stageKillCount = RequiredKills;
                data.bossUnlocked = true;
                data.bossChallengeRequested = true; // 최초 1회 자동 도전
            }
        }
        Changed?.Invoke();
    }

    public void OnPlayerDefeated(EnemySnapshot enemy)
    {
        if (enemy.IsBoss)
            data.bossChallengeRequested = false; // 보스 실패 후 일반 몬스터 반복 사냥
        Changed?.Invoke();
    }

    public bool RequestBossChallenge()
    {
        if (!data.bossUnlocked || data.bossChallengeRequested) return false;
        data.bossChallengeRequested = true;
        Changed?.Invoke();
        return true;
    }
}
