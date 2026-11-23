using System.Collections.Generic;
using UnityEngine;

// 스테이지 에셋들을 모은 카탈로그.
[CreateAssetMenu(fileName = "MonsterCatalog", menuName = "Idle RPG/Monster Catalog")]
public class MonsterCatalog : ScriptableObject
{
    [SerializeField] private List<StageDefinition> stages = new List<StageDefinition>();

    public StageDefinition GetStageDefinition(int currentStage)
    {
        // 정확한 스테이지가 있으면 사용. 없으면 이전 단계 중 가장 가까운 템플릿 재사용.
        // 따라서 1, 5, 10 스테이지만 설정해도 중간 스테이지를 진행할 수 있다.
        // 주석
        StageDefinition result = null;
        foreach (var stage in stages)
        {
            if (stage == null || stage.stageNumber > currentStage) continue;
            if (result == null || stage.stageNumber > result.stageNumber) result = stage;
        }
        return result;
    }
}
