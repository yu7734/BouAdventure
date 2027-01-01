using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField,Header("敵オブジェクト")]
    private GameObject enemy;
    private ActiveDistance activeDistance;

    [SerializeField] private Player player;
    [SerializeField] private EnemyPool.PoolType poolType;

    private void Awake()
    {
        activeDistance = GetComponent<ActiveDistance>();
        player = FindObjectOfType<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if(player == null || !activeDistance.GetSpawnActive()) return;

        Vector3 playerPos = player.transform.position;
        Vector3 cameraMaxPos = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height));
        Vector3 scale = enemy.transform.lossyScale;
        
        float distance = Vector2.Distance(transform.position, new Vector2(playerPos.x, transform.position.y));
        float spawnDis = Vector2.Distance(playerPos, new Vector2(cameraMaxPos.x + scale.x / 2, playerPos.y));

        EnemyPool.instance.SetSummonPosition(this.gameObject.transform.position);
        EnemyPool.instance.GetEnemy(poolType);
        this.gameObject.SetActive(false);
    }
}
