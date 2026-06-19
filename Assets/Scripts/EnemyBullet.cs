using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBullet : Enemy
{

    [SerializeField, Header("攻撃力")]
    private int attackPowerBullet;
    [SerializeField, Header("弾の速度")]
    public float bulletSpeed;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //Shot();
    }

    private void Shot()
    {
        //プレイヤーオブジェクトを取得
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        //プレイヤーとの方向を計算
        Vector2 dir = (player.transform.position - transform.position).normalized;

        //弾を生成
        //GameObject bullet = Instantiate(shot, transform.position, Quaternion.identity);

        //Rigidbody2D取得
        Rigidbody2D rb = this.gameObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            //float bulletSpeed = 5f;//弾の速さ
            rb.linearVelocity = dir * bulletSpeed;
        }
    }

    // void OnCollisionEnter2D(Collision collision)
    // {
    //     if (collision.gameObject.tag == "Player")
    //     {
    //         Destroy(gameObject);
    //     }
    // }

    void OnTriggerEnter2D(Collider2D other)//プレイヤーに当たったら消す
    {
        if (other.gameObject.tag == "Player")
        {
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                PlayerDamage(player);
            }
            Destroy(gameObject);
        }
        else if (other.gameObject.tag == "DestroyZone")
        {
            Destroy(gameObject);
        }
    }
    
    public void PlayerDamage(Player player)//プレイヤーに当たったら
    {
        player.Damage(attackPowerBullet);
    }
}
