using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField,Header("コインSE")]
    private GameObject coinSE;

    //プレイヤーが触れたら
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Instantiate(coinSE);//音を出す
            Destroy(gameObject);//消す
        }
    }
}
