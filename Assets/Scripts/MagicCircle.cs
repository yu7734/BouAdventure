using UnityEngine;

public class MagicCircle : MonoBehaviour
{
    [SerializeField] public Transform circle;
    [SerializeField] public GameObject enemy;

    [SerializeField] private float time = 0;
    [SerializeField] private float summonTime = 2.5f;

    void Start()
    {
        EnemyPool.instance.SetSummonPosition(circle.position);
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        EnemySummon();
    }

    private void EnemySummon()
    {
        if(time > summonTime)
        {
            EnemyPool.instance.GetEnemy();
            time = 0f;
        }
    }
}
