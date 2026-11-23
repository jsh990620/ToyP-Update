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

        // 이전 저장 데이터에서 보스에게 패배한 후 2/2 처치 수가 남아 있던 상태를 정리.
        // 다시 일반 몬스터를 지정된 수만큼 처치하면 자동으로 보스에 재도전한다.
        if (data.bossUnlocked && !data.bossChallengeRequested &&
            data.stageKillCount >= RequiredKills)
        {
            data.stageKillCount = 0;
        }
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
        else if (!data.bossChallengeRequested)
        {
            // 보스전 실패 후에도 일반 몬스터 처치 수를 다시 쌓을 수 있어야 한다.
            data.stageKillCount++;
            if (data.stageKillCount >= RequiredKills)
            {
                data.stageKillCount = RequiredKills;
                data.bossUnlocked = true;
                data.bossChallengeRequested = true; // 매번 조건 충족 시 자동 도전
            }
        }
        Debug.Log($"[Stage] {CurrentStage} 처치 {KillCount}/{RequiredKills}, 보스해금={BossUnlocked}, 보스요청={BossChallengeRequested}");
        Changed?.Invoke();
    }

    public void OnPlayerDefeated(EnemySnapshot enemy)
    {
        if (enemy.IsBoss)
        {
            data.bossChallengeRequested = false;
            data.stageKillCount = 0; // 일반 몬스터를 다시 RequiredKills마리 잡으면 자동 재도전
        }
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
