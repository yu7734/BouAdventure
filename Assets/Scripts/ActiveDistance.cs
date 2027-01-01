using UnityEngine;

public class ActiveDistance : MonoBehaviour
{
    [SerializeField] private float magicCircleDistance;
    [SerializeField] private Player player;
    private bool spawnActive;

    // Update is called once per frame
    void Update()
    {
        SpawnRange();
    }

    private void SpawnRange()
    {
        if (player == null) return;

        Vector3 playerPos = player.transform.position;//プレイヤーの位置
        Vector3 cameraMaxPosition = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height));//カメラの位置
        Vector3 scale = this.gameObject.transform.localScale;

        float distance = Vector2.Distance(transform.position, new Vector2(playerPos.x, transform.position.y));
        float spawnDis = Vector2.Distance(playerPos, new Vector2(cameraMaxPosition.x + scale.y / 2, playerPos.y));

        if (this.gameObject.CompareTag("MagicCircle"))
            spawnDis = Vector2.Distance(playerPos, new Vector2(cameraMaxPosition.x * magicCircleDistance + scale.y / 2, playerPos.y));

        //プレイヤーがspawnDisの範囲に入ったら
        if (distance <= spawnDis /*&& spawnDis >= distance*/)
        {
            spawnActive = true;
        }
    }

    //SpawnActiveのゲッター
    public bool GetSpawnActive()
    {
        return spawnActive;
    }

    public void SetSpawnActive(bool sa)
    {
        spawnActive = sa;
    }
}
