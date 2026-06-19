using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField,Header("決定音")]
    private GameObject submitSE;
    public GameObject fade2;//フェードオブジェクト
    private bool bStart;
    private Fade fade;//フェード
    // Start is called before the first frame update
    void Start()
    {
        bStart = false;
        fade = FindObjectOfType<Fade>();
        fade.FadeStart(TitleStart);//フェード
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void TitleStart()
    {
        bStart = true;
    }

    private void ChangeScene()//シーン切り替え
    {
        SceneManager.LoadScene("Story");
    }

    public void OnSpaceClick(InputAction.CallbackContext context)//スペースキーを押したらスタート
    {
        if(!context.performed && bStart)//フェード演出が終わったら
        {
            fade2.SetActive(true);
            fade.FadeStart(ChangeScene);//シーン切り替え
            bStart = false;
            Instantiate(submitSE);
        }
    }

    public void OnQuit(InputAction.CallbackContext context)
    {
        if(!context.performed) return;
        Application.Quit();
    }

    public void StartButton()//スタートボタン
    {
        fade2.SetActive(true);
            fade.FadeStart(ChangeScene);
            bStart = false;
            Instantiate(submitSE);
    }

    public void QuitButton()//終了ボタン
    {
        Application.Quit();
    }
}
