using System.Collections.Generic;
using UnityEngine;

// 각 스테이지에 어떤 일반 몬스터/보스가 나오는지 지정.
[CreateAssetMenu(fileName = "Stage_", menuName = "Idle RPG/Stage Definition")]

public class StageDefinition : ScriptableObject
{

    [Header("오프라인 보상")]
    [Tooltip("이 스테이지에서 일반 몬스터를 1시간 동안 자동 사냥했을 때 얻는 기준 골드")]
    [Min(0)] public int onlineGoldPerHour = 1000;
    [Min(1)] public int stageNumber = 1;
    [Min(1)] public int killsToUnlockBoss = 10;
    public List<MonsterDefinition> normalMonsters = new List<MonsterDefinition>();
    public MonsterDefinition bossMonster;

    public MonsterDefinition GetRandomNormalMonster()
    {
        if (normalMonsters == null) return null;
        var candidates = normalMonsters.FindAll(x => x != null);
        if (candidates.Count == 0) return null;
        return candidates[Random.Range(0, candidates.Count)];
    }
}
