using System.Collections;
using System.Collections.Generic;
//using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;
//using UnityEngine.UI;

public class PlayerHP : MonoBehaviour
{
    [SerializeField,Header("HPアイコン")]
    private GameObject playerIcon;

    private Player player;
    private int beforeHP;
    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<Player>();
        beforeHP = player.GetHP();
        CreateHPIcon();
    }

    private void CreateHPIcon()
    {
        for(int i = 0; i < player.GetHP(); i++)
        {
            GameObject playerHPObj = Instantiate(playerIcon);
            playerHPObj.transform.parent = transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        ShowHPIcon();
    }

    private void ShowHPIcon()
    {
        if(beforeHP == player.GetHP()) return;

        UnityEngine.UI.Image[] icons = transform.GetComponentsInChildren<UnityEngine.UI.Image>();
        // 必要に応じて新しいアイコンを生成
        int hpDiff = player.GetHP() - icons.Length;
        for(int i = 0; i < hpDiff; i++)
        {
            GameObject newIcon = Instantiate(playerIcon,transform);
        }
        // HPに応じて表示・非表示を切り替え
        icons = transform.GetComponentsInChildren<UnityEngine.UI.Image>();
        for(int i = 0; i < icons.Length; i++)
        {
            icons[i].gameObject.SetActive(i < player.GetHP());
        }
        beforeHP = player.GetHP();
    }
}
