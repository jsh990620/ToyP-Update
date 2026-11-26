using System.Collections.Generic;
using UnityEngine;

// 스테이지 에셋들을 모은 카탈로그.
[CreateAssetMenu(fileName = "MonsterCatalog", menuName = "Idle RPG/Monster Catalog")]
public class MonsterCatalog : ScriptableObject
{
    [SerializeField] private List<StageDefinition> stages = new List<StageDefinition>();

    public StageDefinition GetStageDefinition(int currentStage)
    {
        if (stages == null || stages.Count == 0)
            return null;

        int stageNumber = Mathf.Clamp(currentStage, 1, stages.Count);
        return stages[stageNumber - 1];
    }
}
