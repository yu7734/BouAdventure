using UnityEngine;
using UnityEngine.Pool;

public class EnemyPool : MonoBehaviour
{
    //シングルトン作成
    public static EnemyPool instance;

    private void Awake()
    {
        //インスタンスが入っていない場合
        if (instance == null)
        {
            instance = this;
        }
        //インスタンスがすでに入っている場合
        else
        {
            Destroy(this.gameObject);
        }
    }

    //オブジェクトプールの作成
    ObjectPool<GameObject> pool;　//ObjedtPool型の変数を宣言
    public GameObject enemyPrefab; //オブジェクトプールで管理するオブジェクトを指定
    private Vector2 GetPosition;
    
    void Start()
    {
        //オブジェクトプールのインスタンスを作成する
        pool = new ObjectPool<GameObject>(
            CreateEnemy,
            OnGetEnemy,
            OnReturnEnemy,
            OnDestroyEnemy,
            false,
            2,
            20);
    }

    GameObject CreateEnemy()
    {
        return Instantiate(enemyPrefab); //Prefabオブジェクトを生成する処理
    }

    void OnGetEnemy(GameObject obj)
    {
        obj.SetActive(true);
        obj.transform.position = GetPosition;
    }

    void OnReturnEnemy(GameObject obj)
    {
        obj.SetActive(false); //オブジェクトを非アクティブ化する処理
    }

    private void OnDestroyEnemy(GameObject obj)
    {
        Destroy(obj); //オブジェクトを破壊する処理
    }

    //他クラスから敵を取り出すてｍの処理
    public void GetEnemy()
    {
        pool.Get();
    }

    //他のクラスから敵をプールに戻すための処理
    public void ReleaseEnemy(GameObject obj)
    {
        pool.Release(obj);
    }

    public void SetSummonPosition(Vector2 tf)
    {
        GetPosition = new Vector2(tf.x, tf.y);
    }
}
