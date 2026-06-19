using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveGround : MonoBehaviour
{
    [Header("移動経路")] public GameObject[] movePoint;
    [Header("速さ")] public float speed;

    private Rigidbody2D rigid = null;
    private int nowPoint = 0;
    private bool returnPoint = false;
    private Vector2 myVelocity = Vector2.zero;
    private Vector2 oldPos = Vector2.zero;
    // Start is called before the first frame update
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        //動く床を移動経路0番の位置へ
        if (movePoint != null && movePoint.Length > 0 && rigid != null)
        {
            rigid.position = movePoint[0].transform.position;
            oldPos = rigid.position;
        }
    }

    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     //衝突したら床の子オブジェクトにする
    //     if (collision.gameObject.CompareTag("Player"))
    //         collision.transform.SetParent(transform,true);
    // }

    // private void OnCollisionExit2D(Collision2D collision)
    // {
    //     //床から離れたら床の子オブジェクトを解除
    //     if (collision.gameObject.CompareTag("Player") &&
    //         collision.transform != null &&
    //         collision.gameObject.activeInHierarchy)
    //         collision.transform.SetParent(null);
    // }

    public Vector2 GetVector()//外から速度を読む
    {
        return myVelocity;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //通常進行
        if (!returnPoint)
        {
            int nextPoint = nowPoint + 1;
            //目標のポイントとの誤差がわずかになるまで移動
            if (Vector2.Distance(transform.position, movePoint[nextPoint].transform.position) > 0.1f)
            {
                //現在地から次のポイントへのベクトルを作成
                Vector2 toVector = Vector2.MoveTowards(transform.position,
                                                        movePoint[nextPoint].transform.position,
                                                        speed * Time.deltaTime);
                //次のポイントへ
                rigid.MovePosition(toVector);
            }
            else
            {
                rigid.MovePosition(movePoint[nextPoint].transform.position);
                nowPoint++;

                //現在地が配列の最後だった場合
                if (nowPoint + 1 >= movePoint.Length)
                {
                    returnPoint = true;
                }
            }

        }
        else
        {
            int nextPoint = nowPoint - 1;
            //目標のポイントとの誤差がわずかになるまで移動
            if (Vector2.Distance(transform.position, movePoint[nextPoint].transform.position) > 0.1f)
            {
                //現在地から次のポイントへのベクトルを作成
                Vector2 toVector = Vector2.MoveTowards(transform.position,
                                                        movePoint[nextPoint].transform.position,
                                                        speed * Time.deltaTime);
                //次のポイントへ
                rigid.MovePosition(toVector);
            }
            else
            {
                rigid.MovePosition(movePoint[nextPoint].transform.position);
                nowPoint--;

                //現在地が配列の最初だった場合
                if (nowPoint <= 0)
                {
                    returnPoint = false;
                }
            }
        }
        //速さ＝（現在地-前の位置=進んだ距離）÷ 時間
        myVelocity = (rigid.position - oldPos) / Time.deltaTime;
        oldPos = rigid.position;//前の位置
    }
}
