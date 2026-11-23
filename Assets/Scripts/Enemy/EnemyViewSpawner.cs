using UnityEngine;

// 초기 Spawn은 GameManager.Awake()에서 이미 발생했을 수 있으므로 Start에서 현재 적도 읽습니다.
public class EnemyViewSpawner : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private Transform spawnPoint;

    private EnemyView currentView;

    private void Start()
    {
        if (game == null || game.Battle == null || spawnPoint == null)
        {
            Debug.LogError("EnemyViewSpawner: GameManager와 SpawnPoint를 연결하세요.", this);
            enabled = false;
            return;
        }

        game.Battle.EnemySpawned += OnEnemySpawned;
        game.Battle.PlayerAttacked += OnPlayerAttacked;
        game.Battle.EnemyAttacked += OnEnemyAttacked;
        game.Battle.EnemyKilled += OnEnemyKilled;

        if (game.Battle.CurrentEnemy != null)
            OnEnemySpawned(game.Battle.CurrentEnemy);
    }

    private void OnEnemySpawned(EnemySnapshot enemy)
    {
        if (currentView != null)
        {
            Destroy(currentView.gameObject);
            currentView = null;
        }

        if (enemy == null || enemy.Definition == null || enemy.Definition.prefab == null)
        {
            Debug.LogWarning("몬스터 데이터의 Prefab 필드가 비어 있습니다.", this);
            return;
        }

        GameObject instance = Instantiate(
            enemy.Definition.prefab,
            spawnPoint.position,
            spawnPoint.rotation,
            spawnPoint);

        currentView = instance.GetComponent<EnemyView>();
        if (currentView == null)
            currentView = instance.GetComponentInChildren<EnemyView>(true);

        if (currentView == null)
            Debug.LogWarning($"{instance.name} 프리팹에 EnemyView가 없습니다.", instance);
    }

    private void OnPlayerAttacked() => currentView?.PlayHit();
    private void OnEnemyAttacked() => currentView?.PlayAttack();
    private void OnEnemyKilled(EnemySnapshot enemy) => currentView?.PlayDeath();

    private void OnDestroy()
    {
        if (game == null || game.Battle == null) return;
        game.Battle.EnemySpawned -= OnEnemySpawned;
        game.Battle.PlayerAttacked -= OnPlayerAttacked;
        game.Battle.EnemyAttacked -= OnEnemyAttacked;
        game.Battle.EnemyKilled -= OnEnemyKilled;
    }
}
