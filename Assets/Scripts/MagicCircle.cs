using UnityEngine;

public class MagicCircle : MonoBehaviour
{
    [SerializeField] public Transform circle;
    [SerializeField] public GameObject enemy;

    [SerializeField] private float time = 0;
    [SerializeField] private float summonTime = 2.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
            Instantiate(enemy , circle.position, Quaternion.identity);
            time = 0f;
        }
    }
}
