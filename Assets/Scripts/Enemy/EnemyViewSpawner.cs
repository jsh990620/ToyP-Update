using UnityEngine;

// 몬스터가 바뀔 때 프리팹을 교체하고 BattleManager 이벤트를 연출로 변환한다.
// 자체적인 HP / 데미지 / 공격 타이머는 절대 관리하지 않는다.
public class EnemyViewSpawner : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private Transform spawnPoint;

    private GameObject currentEnemyObject;
    private MonsterAnimator currentAnimator;

    private void Start()
    {
        if (game == null || game.Battle == null || spawnPoint == null)
        {
            Debug.LogError("EnemyViewSpawner: GameManager 및 SpawnPoint를 Inspector에 연결하세요.", this);
            enabled = false;
            return;
        }

        game.Battle.EnemySpawned += OnEnemySpawned;
        game.Battle.PlayerAttacked += OnPlayerAttacked;
        game.Battle.EnemyAttacked += OnEnemyAttacked;
        game.Battle.EnemyKilled += OnEnemyKilled;

        // GameManager.Awake에서 이미 발생한 첫 스폰 이벤트를 놓치지 않도록 한다.
        if (game.Battle.CurrentEnemy != null)
            OnEnemySpawned(game.Battle.CurrentEnemy);
    }

    private void OnEnemySpawned(EnemySnapshot enemy)
    {
        if (currentEnemyObject != null)
            Destroy(currentEnemyObject);

        currentEnemyObject = null;
        currentAnimator = null;

        if (enemy == null || enemy.Definition == null || enemy.Definition.prefab == null)
        {
            Debug.LogWarning("몬스터 Definition에 Prefab이 연결되지 않았습니다.", this);
            return;
        }

        currentEnemyObject = Instantiate(
            enemy.Definition.prefab,
            spawnPoint.position,
            spawnPoint.rotation,
            spawnPoint);

        currentAnimator = currentEnemyObject.GetComponentInChildren<MonsterAnimator>(true);

        if (currentAnimator == null)
            Debug.LogWarning($"{enemy.Name} 프리팹에 MonsterAnimator가 없습니다.", currentEnemyObject);
        else
            currentAnimator.Idle(true);
    }

    private void OnPlayerAttacked() => currentAnimator?.Hit();
    private void OnEnemyAttacked() => currentAnimator?.Attack();
    private void OnEnemyKilled(EnemySnapshot enemy) => currentAnimator?.Dead();

    private void OnDestroy()
    {
        if (game == null || game.Battle == null) return;

        game.Battle.EnemySpawned -= OnEnemySpawned;
        game.Battle.PlayerAttacked -= OnPlayerAttacked;
        game.Battle.EnemyAttacked -= OnEnemyAttacked;
        game.Battle.EnemyKilled -= OnEnemyKilled;
    }
}
