using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainManager : MonoBehaviour
{
    [SerializeField,Header("ゲームオーバーUI")]
    private GameObject gameOverUI;
    [SerializeField,Header("ゲームクリアUI")]
    private GameObject gameClearUI;
    [SerializeField,Header("BGM")]
    private AudioSource bgm;
    [SerializeField,Header("決定音")]
    private GameObject submitSE;
    [SerializeField,Header("ゲームクリアSE")]
    private GameObject gameClearSE;
    [SerializeField,Header("ゲームオーバーSE")]
    private GameObject gameOverSE;


    private GameObject player;
    public bool bShowUI;
    public bool gameClearShowUI;
    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<Player>().gameObject;
        bShowUI = false;
        gameClearShowUI = false;
        FindObjectOfType<Fade>().FadeStart(MainStart);

        //プレイヤーや敵を一旦止める
        player.GetComponent<Player>().enabled = false;
        player.GetComponent<PlayerInput>().enabled = false;
        foreach (EnemySpawner enemySpawner in FindObjectsOfType<EnemySpawner>())
        {
            enemySpawner.enabled = false;//スポーンさせない
        }
    }

    private void MainStart()
    {
        //プレイヤーと敵を動くようにする
        player.GetComponent<Player>().enabled = true;
        player.GetComponent<PlayerInput>().enabled = true;
        foreach (EnemySpawner enemySpawner in FindObjectsOfType<EnemySpawner>())
        {
            enemySpawner.enabled = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        showGameOverUI();
    }

    private void showGameOverUI()//ゲームオーバー
    {
        if(player != null  || gameOverUI.activeSelf) return;

        gameOverUI.SetActive(true);
        bShowUI = true;
        bgm.Stop();
        Instantiate(gameOverSE);
    }

    public void ShowGameClearUI()//ゲームクリア
    {
        if(gameClearUI.activeSelf) return;

        gameClearUI.SetActive(true);
        bShowUI = true;
        gameClearShowUI = true;
        bgm.Stop();
        Instantiate(gameClearSE);
    }

    public void OnRestart(InputAction.CallbackContext context)
    {
        if(bShowUI && gameClearShowUI && context.performed){//ゲームクリア時
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextScene = currentIndex + 1;

            Debug.Log("ReStartが押された");

            if (nextScene < SceneManager.sceneCountInBuildSettings)
            {
                Instantiate(submitSE);
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                SceneManager.LoadScene("Title");
            }
        }
        else if (bShowUI && context.performed)
        {
            Instantiate(submitSE);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void RestartButton()
    {
        if(bShowUI && gameClearShowUI){//ゲームクリア時
            int currentIndex = SceneManager.GetActiveScene().buildIndex;
            int nextScene = currentIndex + 1;

            Debug.Log("ReStartが押された");

            if (nextScene < SceneManager.sceneCountInBuildSettings)
            {
                Instantiate(submitSE);
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                SceneManager.LoadScene("Title");
            }
        }
        else if (bShowUI)
        {
            Instantiate(submitSE);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void OnEscape(InputAction.CallbackContext context)
    {
        if(!context.performed) return;
        Application.Quit();
    }
}
