using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy2 : Enemy
{
    [Header("移動速度")]
    private float moveSpeedEne2 = 4;
    private int attackPowerEne2 = 1;
    [SerializeField, Header("ジャンプ力")]
    private float jumpPower;
    private Vector2 moveDirectionEne2;

    private Rigidbody2D rigidEne2;
    private Animator animeEne2;
    private bool bFloorEne2;

    // Start is called before the first frame update
    void Start()
    {
        rigidEne2 = GetComponent<Rigidbody2D>();
        animeEne2 = GetComponent<Animator>();
        moveDirectionEne2 = Vector2.left;
        bFloorEne2 = true;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        ChangeMoveDirection();
        LookMoveDirection();
        HitFloor();
    }

    private void Move()//動き
    {
        //if(! bFloor)return;
        rigidEne2.linearVelocity = new Vector2(moveDirectionEne2.x * moveSpeedEne2, rigidEne2.linearVelocity.y);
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
                Jump();
            }
    }

    private void Jump()
    {
        rigidEne2.linearVelocity = new Vector2(rigidEne2.linearVelocity.x, 0.0f);
        rigidEne2.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }

    private void LookMoveDirection()
    {
        if (moveDirectionEne2.x < 0.0f)
        {
            transform.eulerAngles = Vector3.zero;
        }
        else if (moveDirectionEne2.x > 0.0f)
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
            bFloorEne2 = false;
            animeEne2.SetBool("IsIdle", true);
        }
        else if(rayHit.transform.tag == "Floor" && !bFloorEne2)
        {
            bFloorEne2 = true;
            animeEne2.SetBool("IsIdle", false);
        }
    }

    public void PlayerDamage(Player player)//プレイヤーに当たったら
    {
        player.Damage(attackPowerEne2);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag=="DestroyZone")
        {
            Destroy(gameObject);
        }
    }
}
