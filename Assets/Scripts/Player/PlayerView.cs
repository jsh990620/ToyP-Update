using UnityEngine;

// SPUM 캐릭터 외형은 기존 생성 프리팹을 사용하고, 공격 트리거만 연결합니다.
public class PlayerView : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private Animator spumAnimator; // SPUM 프리팹 내부 UnitRoot의 Animator
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private string hitTrigger = ""; // 있으면 Inspector에서 지정 (선택)

    private void Start()
    {
        if (game == null || game.Battle == null)
        {
            Debug.LogError("PlayerView: GameManager를 연결하세요.", this);
            enabled = false;
            return;
        }

        if (spumAnimator == null)
        {
            Debug.LogWarning("PlayerView: UnitRoot의 Animator를 연결하세요.", this);
        }

        game.Battle.PlayerAttacked += OnPlayerAttacked;
        game.Battle.EnemyAttacked += OnEnemyAttacked;
    }

    private void OnPlayerAttacked()
    {
        FireTrigger(attackTrigger);
    }

    private void OnEnemyAttacked()
    {
        FireTrigger(hitTrigger);
    }

    private void FireTrigger(string parameter)
    {
        if (spumAnimator == null || string.IsNullOrWhiteSpace(parameter)) return;

        bool exists = false;
        foreach (AnimatorControllerParameter p in spumAnimator.parameters)
        {
            if (p.name == parameter && p.type == AnimatorControllerParameterType.Trigger)
            {
                exists = true;
                break;
            }
        }

        if (exists)
            spumAnimator.SetTrigger(parameter);
        else
            Debug.LogWarning($"SPUM Animator에 Trigger '{parameter}'가 없습니다. Animator Parameters를 확인하세요.", this);
    }

    private void OnDestroy()
    {
        if (game == null || game.Battle == null) return;
        game.Battle.PlayerAttacked -= OnPlayerAttacked;
        game.Battle.EnemyAttacked -= OnEnemyAttacked;
    }
}
