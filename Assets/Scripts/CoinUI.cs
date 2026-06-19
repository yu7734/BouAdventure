using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CoinUI : MonoBehaviour
{
    [SerializeField,Header("コインの画像")]
    private Image coinImage;
    [SerializeField,Header("コインの数を表示")]
    private Text coinText;
    public int coin = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Coin")//コインに触れたら
        {
            coin++;
            UpdateCoinUI();
        }
    }

    void UpdateCoinUI()//コインUI
    {
        coinText.text = ":" + coin.ToString();//TextUIの表示を更新
    } 
}
