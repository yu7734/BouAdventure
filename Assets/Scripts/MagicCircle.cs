using UnityEngine;

public class MagicCircle : MonoBehaviour
{
    [SerializeField] public Transform circle;
    private ActiveDistance activeDistance;

    private float time = 0;//ŠÔ‚ÌéŒ¾
    [SerializeField] private float summonTime = 2.5f;//¢Š«‚·‚éŠÔ
    [SerializeField, Header("¢Š«‚·‚é“G")] private EnemyPool.PoolType poolType;

    private void Awake()
    {
        activeDistance = GetComponent<ActiveDistance>();
    }

    // Update is called once per frame
    void Update()
    {
        EnemySummon();
    }

    private void EnemySummon()
    {
        //ƒXƒ|[ƒ“‰Â”\”ÍˆÍ“à‚È‚ç
        if (!activeDistance.GetSpawnActive()) return;
        time += Time.deltaTime;

        //ˆê’èŠÔ‚Å“G‚ğ—N‚­
        if (time > summonTime)
        {
            EnemyPool.instance.SetSummonPosition(circle.position);
            EnemyPool.instance.GetEnemy(poolType);
            time = 0f;
        }
    }
}
