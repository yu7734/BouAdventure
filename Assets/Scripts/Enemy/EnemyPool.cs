using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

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

    //プールの種類を定義する型
    public enum PoolType
    {
        WalkEnemy,
        RunEnemy,
        ShotEnemy
    }

    //各プールで持たせたい変数をまとめたクラス
    [System.Serializable]
    public class PoolContent
    {
        public PoolType type;
        public GameObject obj;
    }

    //インスペクターから複数のPoolContentを管理
    [SerializeField] List<PoolContent> contents;

    //PoolTypeをキーにしてオブジェクトプールにアクセス
    Dictionary<PoolType, ObjectPool<GameObject>> pools = 
        new Dictionary<PoolType, ObjectPool<GameObject>>();

    [SerializeField, Header("初期のプールの容量")] 
    private int initCapacity;
    [SerializeField, Header("プール内オブジェクトの上限数")] 
    private int maxSize;
    private Vector2 GetPosition;
    
    void Start()
    {
        foreach (var content in contents)
        {
            //オブジェクトプールのインスタンスを作成する
            ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
                () => Instantiate(content.obj),   //オブジェクト生成の際の処理  
                (obj) => OnGetEnemy(obj),         //オブジェクトを取り出す際の処理
                (obj) => obj.SetActive(false),    //オブジェクトを返却する際の処理
                (obj) => Destroy(obj),            //プールが上限を超えた場合の処理
                true,                             //すでにプール内にいるオブジェクトを返却した際にエラー表示するか
                initCapacity,                     //初期のプールの容量
                maxSize);                         //プール内オブジェクトの上限数

            //Dictionaryに登録する
            pools.Add(content.type, pool);
        }

        InitialStack(); //初期時点におけるスタック生成処理
    }

    //オブジェクト生成
    void InitialStack()
    {
        GameObject[] obj = new GameObject[maxSize];

        foreach (var content in contents)
        {
            for (int i = 0; i < maxSize; i++)
            {
                obj[i] = Instantiate(content.obj);
            }
            for (int i = 0; i < maxSize; i++)
            {
                pools[content.type].Release(obj[i]);
            }
        }
    }

    //オブジェクトを取得した際の処理
    void OnGetEnemy(GameObject obj)
    {
        obj.SetActive(true);
        obj.transform.position = GetPosition;
    }

    //他クラスから敵を取得するためのメソッド
    public void GetEnemy(PoolType type)
    {
        pools[type].Get();
    }

    //他のクラスから敵をプールに戻すための処理
    public void ReleaseEnemy(PoolType type, GameObject obj)
    {
        pools[type].Release(obj);
    }

    //無限湧きの場所を設定するメソッド
    public void SetSummonPosition(Vector2 tf)
    {
        GetPosition = new Vector2(tf.x, tf.y);
    }
}
