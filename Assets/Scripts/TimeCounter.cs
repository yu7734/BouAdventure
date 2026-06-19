using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeCounter : MonoBehaviour
{
    //カウントダウン
    public float countDown = 5.0f;

    private bool isCountDown;
    //時間を表示するテキスト
    public Text timeText;

    public MainManager mainManager;

    //Player myplayer = new Player();
    [SerializeField, Header("Player")]
    public GameObject  player;
    // Start is called before the first frame update
    void Start()
    {
        //Player myplayer = new Player();
        isCountDown = true;
    }

    // Update is called once per frame
    void Update()
    {
        //時間をカウントダウン
        if (isCountDown)
            countDown -= Time.deltaTime;
        //時間を表示
        timeText.text = countDown.ToString("f1");

        if (mainManager.gameClearShowUI || mainManager.bShowUI)
        {
            Debug.Log(mainManager.gameClearShowUI);
            Debug.Log(mainManager.bShowUI);
            isCountDown = false;
        }

        //countDownが0になったら
        if (countDown <= 0)
        {
            timeText.text = "0.0";
            Destroy(player);
        }
    }
}
