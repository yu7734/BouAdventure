using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemycopy : MonoBehaviour
{
    [SerializeField,Header("移動速度")]
    private float moveSpeed;
    [SerializeField,Header("攻撃力")]
    private int attackPower;
    [SerializeField, Header("ジャンプ力")]
    private float jumpPower;
    [SerializeField, Header("Enemy")]
    private GameObject enemy;
    [SerializeField, Header("Enemy2")]
    private GameObject enemy2;
    [SerializeField, Header("Enemy3")]
    private GameObject enemy3;
    [SerializeField, Header("弾")]
    private GameObject shot;
    [SerializeField, Header("弾の速度")]
    float bulletSpeed;
    [SerializeField, Header("撃つまでの時間")]
    private float span;
    private Vector2 moveDirection;

    private Rigidbody2D rigid;
    private Animator anime;
    private bool bFloor;
    private float timer = 0;

    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        anime = GetComponent<Animator>();
        moveDirection = Vector2.left;
        bFloor = true;
    }

    // Update is called once per frame
    void Update()
    {
        this.timer += Time.deltaTime;
            Move();
            ChangeMoveDirection();
            LookMoveDirection();
            if(gameObject != enemy3)
                HitFloor();
        if (this.timer > this.span && gameObject == enemy3)
            {
                this.timer = 0;
                Shot();

            }
    }

    private void Move()//動き
    {
        if(! bFloor)return;
        rigid.linearVelocity = new Vector2(moveDirection.x * moveSpeed, rigid.linearVelocity.y);
    }

    private void ChangeMoveDirection()//壁に触れたら向きを変える
    {
        Vector2 halfSize = transform.lossyScale / 2.0f;
        int layerMask = LayerMask.GetMask("Floor");
        RaycastHit2D ray = Physics2D.Raycast(transform.position, -transform.right, halfSize.x + 0.1f, layerMask);
        if(ray.transform == null)return;
        if (ray.transform.tag == "Floor" || ray.transform.tag == "GrandMove")
        {
            if (gameObject == enemy)
                moveDirection = -moveDirection;
                Jump();
        }
    }
    
    private void Jump()//ジャンプ
    {
        rigid.linearVelocity = new Vector2(rigid.linearVelocity.x, 0.0f);
        rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }

    private void LookMoveDirection()
    {
        if (moveDirection.x < 0.0f)
        {
            transform.eulerAngles = Vector3.zero;
        }
        else if (moveDirection.x > 0.0f)
        {
            transform.eulerAngles = new Vector3(0.0f, 180.0f, 0.0f);
        }
    }

    private void HitFloor()//床に触れたら
    {
        int layerMask = LayerMask.GetMask("Floor");
        Vector3 rayPos = transform.position - new Vector3(0.0f, transform.lossyScale.y / 2.0f);
        Vector3 raySize = new Vector3(transform.lossyScale.x - 0.1f, 0.1f);
        RaycastHit2D rayHit = Physics2D.BoxCast(rayPos, raySize, 0.0f, Vector2.zero, 0.0f, layerMask);

        if(rayHit.transform == null)
        {
            bFloor = false;
            anime.SetBool("IsIdle", true);
        }
        else if(rayHit.transform.tag == "Floor" && !bFloor)
        {
            bFloor = true;
            anime.SetBool("IsIdle", false);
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
        player.Damage(attackPower);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag=="DestroyZone")
        {
            Destroy(gameObject);
        }
    }
}
