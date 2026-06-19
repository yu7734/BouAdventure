using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Fade : MonoBehaviour
{
    enum Mode
    {
        FadeIn,
        FadeOut,
    }

    [SerializeField, Header("フェードの時間")]
    private float fadeTime;
    [SerializeField, Header("フェードの種類")]
    private Mode mode;

    private bool bFade;//フェードするかしないか
    private float fadeCount;//フェードの時間
    private Image image;//画像イメージ
    private UnityEvent onFadeComplete = new UnityEvent();//変数の中にメソッドを入れられる
    // Start is called before the first frame update
    void Start()
    {
        image = GetComponent<Image>();
        switch(mode)
        {
            case Mode.FadeIn: fadeCount = fadeTime; break;
            case Mode.FadeOut: fadeCount = 0; break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        _Fade();
    }

    private void _Fade()
    {
        if(!bFade) return;

        switch(mode)
        {
            case Mode.FadeIn: FadeIn(); break;
            case Mode.FadeOut: FadeOut(); break;
        }
        float alpha = fadeCount / fadeTime;//alpha値(透明度)を徐々に0に近づく
        image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
    }

    private void FadeIn()
    {
        fadeCount -= Time.deltaTime;//徐々に透明になる
        if(fadeCount <= 0)
        {
            mode = Mode.FadeOut;
            bFade = false;
            onFadeComplete.Invoke();//登録したメソッドを実行
            gameObject.SetActive(false);
        }
    }

    private void FadeOut()
    {
        fadeCount += Time.deltaTime;//徐々に不透明になる
        if(fadeCount >= fadeTime)
        {
            mode = Mode.FadeIn;
            bFade = false;
            onFadeComplete.Invoke();
        }
    }

    public void FadeStart(UnityAction listener)
    {
        if(bFade) return;
        bFade = true;
        onFadeComplete.AddListener(listener);
    }
}
