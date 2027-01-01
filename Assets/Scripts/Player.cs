using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField,Header("移動速度")]
    private float moveSpeed;
    [SerializeField,Header("ジャンプ速度")]
    private float jumpspeed;
    [SerializeField,Header("空中移動速度倍率")]
    private float airMovespeedRate;
    [SerializeField,Header("体力")]
    private int hp;
    [SerializeField,Header("無敵時間")]
    private float damageTime;
    [SerializeField,Header("点滅時間")]
    private float flashTime;
    [SerializeField,Header("ジャンプSE")]
    private GameObject jumpSE;
    [SerializeField,Header("ダメージSE")]
    private GameObject damageSE;
    [SerializeField,Header("ゴール")]
    private GameObject goal;
    [SerializeField,Header("スティック")]
    private FixedJoystick joystick;
    [SerializeField, Header("動く床")]
    public bool checkMoveGround;
    [SerializeField, Header("敵")]
    public GameObject[] enemys;
    [SerializeField]
    public GameObject[] middlePoints;
    public MiddlePoint[] middlePoint;
    public int coin;
    public EnemyBoss enemyBoss;


    private Vector2 inputDirection;//インプットシステム
    private Rigidbody2D rigid;//物理エンジン
    private Animator anime;//アニメ
    private SpriteRenderer spriteRenderer;
    private bool bJump;//ジャンプ
    private bool canJump = true;//ジャンプ出来るか
    private MoveGround moveGrd = null;
    
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        anime = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bJump = false;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        //Jump();
        LookMoveDirec();
        HitFloor();
        //Debug.Log(hp);
    }

    private void Move()//移動に関する事
    {
        float speed = moveSpeed;//一時的な移動スピード
        float horizontal = inputDirection.x;

        if(!IsGrounded())
        {
            if(rigid.linearVelocity.y < 0.0f)//落下中ならスピードを減らす
               speed *= airMovespeedRate;
        }
        if(Mathf.Abs(joystick.Horizontal) > Mathf.Epsilon)//ジョイスティックなら
            horizontal = joystick.Horizontal;
            rigid.linearVelocity = new Vector2(horizontal * speed, rigid.linearVelocity.y);//横移動
        if (!bJump)//地上のみアニメーション再生
            anime.SetBool("Walk", horizontal != 0.0f);//アニメーションに「歩いている」か判断
            
    }

    private void LookMoveDirec()//入力方向に応じてプレイヤーの向きを左右反対
    {
        if(inputDirection.x > 0.0f || joystick.Horizontal > 0.0f)
            transform.localScale = new Vector3(1, 1, 1); // 右向き
        else if(inputDirection.x < 0.0f || joystick.Horizontal < 0.0f)
            transform.localScale = new Vector3(-1, 1, 1); // 左向き
    }

    public void OnMove(InputAction.CallbackContext context)//移動に関する入力処理
    {
        inputDirection = context.ReadValue<Vector2>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy"　|| collision.gameObject.tag == "Enemy2")//敵に触れたら
        {
            HitEnemy(collision.gameObject);
        }
        else if (collision.gameObject.tag == "Boss")
        {
            HitBoss(collision.gameObject);
        }
        else if (collision.gameObject.tag == "Goal")//ゴールに触れたらゲームクリア
        {
            FindObjectOfType<MainManager>().ShowGameClearUI();
            enabled = false;
            GetComponent<PlayerInput>().enabled = false;
        }
        if (collision.gameObject == middlePoints[0])
        {
            middlePoint[0].MiddleKey();
        }
        if (collision.gameObject == middlePoints[1])
        {
            middlePoint[1].MiddleKey();
        }
        else if (collision.gameObject.tag == "GrandMove")
        {
            moveGrd = collision.gameObject.GetComponent<MoveGround>();
            transform.SetParent(collision.transform);//床を親に設定
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "GrandMove")
        {
            //動く床から離れた
            moveGrd = null;
            transform.SetParent(null);//床から離れたら親を外す
        }
    }
    

    int goalCoinCount = 25;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Coin")//コインに触れたら
        {
            coin++;
            Debug.Log(coin);
            switch (SceneManager.GetActiveScene().buildIndex)
            {
                case 2:
                    goalCoinCount = 40;
                    break;
            }
            if (coin >= goalCoinCount)//コインが集まったら
                goal.SetActive(true);
        }
    }

    private void HitFloor()
    {
        int layerMask = LayerMask.GetMask("Floor");
        Vector3 rayPos = transform.position - new Vector3(0.0f,transform.lossyScale.y / 2.0f);
        Vector3 raySize = new Vector3(Mathf.Abs(transform.lossyScale.x) - 0.1f, 0.1f);
        RaycastHit2D rayHit = Physics2D.BoxCast(rayPos, raySize, 0.0f, Vector2.zero, 0.0f, layerMask);
        if(rayHit.transform == null)
        {
            bJump = true;
            anime.SetBool("Jump", bJump);
            return;
        }
        if(rayHit.transform.tag == "Floor" && bJump)
        {
            bJump = false;
            anime.SetBool("Jump", bJump);
        }
        Debug.DrawRay(rayPos, Vector3.down * 0.1f, Color.red);
    }

    private bool IsGrounded()//地面に接しているか
{
    int layerMask = LayerMask.GetMask("Floor");
    Vector2 origin = (Vector2)transform.position + Vector2.down * (spriteRenderer.bounds.extents.y + 0.1f);
    Vector2 size = new Vector2(spriteRenderer.bounds.size.x * 0.9f, 0.4f);
    RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0f, Vector2.zero, 0f, layerMask);
    return hit.collider != null;
}

    private void HitEnemy(GameObject enemy)//敵への当たり判定
    {
        float halfScaleY = transform.lossyScale.y / 2.0f;//オブジェクトの縦の大きさ2分の１
        float enemyHalfScaleY = enemy.transform.lossyScale.y / 2.0f;//敵オブジェクトの縦の大きさ2分の１
        if(transform.position.y - (halfScaleY - 0.1f) >= enemy.transform.position.y + (enemyHalfScaleY - 0.1f))//プレイヤーが敵より上なら
        {
            if (enemy.CompareTag("Enemy"))
                EnemyPool.instance.ReleaseEnemy(EnemyPool.PoolType.WalkEnemy, enemy);
            else if (enemy.CompareTag("Enemy2"))
                EnemyPool.instance.ReleaseEnemy(EnemyPool.PoolType.RunEnemy, enemy);
            else
                Destroy(enemy);//敵を倒す
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.x, 0.0f);
            rigid.AddForce(Vector2.up * jumpspeed, ForceMode2D.Impulse);
            anime.Play("Jump", 0, 0);
            Instantiate(jumpSE);
            
        }
        else//ダメージ処理
        {
            enemy.GetComponent<Enemy>().PlayerDamage(this);
            gameObject.layer = LayerMask.NameToLayer("PlayerDamage");
            StartCoroutine(Damage());
        }
    }

    private void HitBoss(GameObject boss)
    {
        float bossScaleY = transform.lossyScale.y / 2.0f;//オブジェクトの縦の大きさ2分の１
        float bossHalfScaleY = boss.transform.lossyScale.y / 2.0f;//敵オブジェクトの縦の大きさ2分の１
        if (transform.position.y - (bossScaleY - 0.1f) >= boss.transform.position.y + (bossHalfScaleY - 0.1f))
        {
            Destroy(boss);//敵を倒す
            enemyBoss.isBossDie = true;
            enemyBoss.BossDie();
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.x, 0.0f);
            rigid.AddForce(Vector2.up * jumpspeed, ForceMode2D.Impulse);
            anime.Play("Jump", 0, 0);
            Instantiate(jumpSE);
        }
        else//ダメージ処理
        {
            float back = 10f;
            boss.GetComponent<Enemy>().PlayerDamage(this);
            gameObject.layer = LayerMask.NameToLayer("PlayerDamage");
            StartCoroutine(Damage());
            if (inputDirection.x < 0)
            {
                //back *= -1;
                rigid.AddForce(-transform.forward * back, ForceMode2D.Impulse);//後ろに下がる
            }
        }
    }

    IEnumerator Damage()//ダメージ演出
    {
        Color color = spriteRenderer.color;
        for(int i = 0; i < damageTime; i++)
        {
            yield return new WaitForSeconds(flashTime);
            spriteRenderer.color = new Color(color.r, color.g,color.b, 0.0f);

            yield return new WaitForSeconds(flashTime);
            spriteRenderer.color = new Color(color.r, color.g,color.b, 1.0f);
        }
        spriteRenderer.color = color;
        gameObject.layer = LayerMask.NameToLayer("Default");
    }

    public void Dead()
    {
        if(hp <= 0)//HPが０になったら
        {
            Destroy(gameObject);
        }
    }

    private void OnBecameInvisible()//画面外処理
    {
        Camera camera = Camera.main;
    if (camera == null)
    {
        Debug.LogWarning("Main Camera が見つかりません！");
        return;
    }
        if(camera.transform.position.y > transform.position.y)
            Destroy(gameObject);
    }

    public void OnJump(InputAction.CallbackContext context)//ジャンプに関する入力処理
    {
        if(!context.performed || bJump || !canJump) return;

        StartCoroutine(DoJump());
    }

    public void Jump()//タッチ操作でジャンプに関する入力処理
    {
        if(bJump || !canJump) return;

        //if(Input.GetMouseButtonDown(0))
            StartCoroutine(DoJump());
    }

    IEnumerator DoJump()
    {
        canJump = false;
        rigid.AddForce(Vector2.up * jumpspeed, ForceMode2D.Impulse);
        Instantiate(jumpSE);

        yield return new WaitForSeconds(0.2f);// 0.2秒くらいジャンプ無効時間
        canJump = true;
    }

// ↓ プレイヤーがダメージを受けた時にフラグを立てる
public bool tookDamage {get; set;} = false;
    public void Damage(int damage)
    {
        int oldHP = hp;
        hp = Mathf.Max(hp - damage, 0);//HPを減らす
        if(hp < oldHP)
            tookDamage = true;
        Instantiate(damageSE);
        Dead();
    }

    public int GetHP()
    {
        return hp;
    }
}
