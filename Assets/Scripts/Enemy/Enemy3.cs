using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Enemy3 : Enemy
{
    //[Header("移動速度")]
    private float moveSpeedEne3 = 0;
    private int attackPowerEne3 = 1;
    [SerializeField, Header("ジャンプ力")]
    private float jumpPower;
    [SerializeField, Header("弾")]
    private GameObject shot;
    [SerializeField, Header("弾の速度")]
    float bulletSpeed;
    [SerializeField, Header("撃つまでの時間")]
    private float span;

    private Vector2 moveDirectionEne3;

    private Rigidbody2D rigidEne3;
    private Animator animeEne3;
    private bool bFloorEne3;

    private float timer = 0;
    //private float span = 1.0f;

    // Start is called before the first frame update
    void Start()
    {
        rigidEne3 = GetComponent<Rigidbody2D>();
        animeEne3 = GetComponent<Animator>();
        moveDirectionEne3 = Vector2.left;
        bFloorEne3 = true;
    }

    // Update is called once per frame
    void Update()
    {
        this.timer += Time.deltaTime;
        Move();
        ChangeMoveDirection();
        LookMoveDirection();
        //HitFloor();
        if (this.timer > this.span)
        {
            this.timer = 0;
            Shot();

        }
    }

    private void Move()//動き
    {
        //if(! bFloor)return;
        rigidEne3.linearVelocity = new Vector2(moveDirectionEne3.x * moveSpeedEne3, rigidEne3.linearVelocity.y);
    }

    private void ChangeMoveDirection()//壁に触れたら向きを変える
    {
        Vector2 halfSize = transform.lossyScale / 2.0f;
        int layerMask = LayerMask.GetMask("Floor");
        RaycastHit2D ray = Physics2D.Raycast(transform.position, -transform.right, halfSize.x + 0.5f, layerMask);
        if (ray.transform == null) return;
        if (ray.transform.tag == "Floor" || ray.transform.tag == "GrandMove")
        {
            //moveDirection = -moveDirection;
            //Jump();
        }
    }

    private void Jump()
    {
        rigidEne3.linearVelocity = new Vector2(rigidEne3.linearVelocity.x, 0.0f);
        rigidEne3.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }

    private void LookMoveDirection()
    {
        if (moveDirectionEne3.x < 0.0f)
        {
            transform.eulerAngles = Vector3.zero;
        }
        else if (moveDirectionEne3.x > 0.0f)
        {
            transform.eulerAngles = new Vector3(0.0f, 180.0f, 0.0f);
        }
    }

    private void Shot()//弾に関する処理
    {
        //プレイヤーオブジェクトを取得
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        //プレイヤーとの方向を計算
        Vector2 dir = (player.transform.position - transform.position).normalized;

        //弾を生成
        GameObject bullet = Instantiate(shot, transform.position, Quaternion.identity);

        //Rigidbody2D取得
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            //float bulletSpeed = 5f;//弾の速さ
            rb.linearVelocity = dir * bulletSpeed;
        }
    }

    public void PlayerDamage(Player player)//プレイヤーに当たったら
    {
        player.Damage(attackPowerEne3);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag=="DestroyZone")
        {
            Destroy(gameObject);
        }
    }
}
