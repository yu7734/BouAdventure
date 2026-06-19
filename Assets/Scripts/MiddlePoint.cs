using Unity.VisualScripting;
using UnityEngine;

public class MiddlePoint : MonoBehaviour
{
    [SerializeField, Header("魔法陣")]
    private GameObject magicCircle;
    [SerializeField]
    private GameObject[] setMagicCircle;
    [SerializeField, Header("敵")]
    private GameObject[] setEnemy;
    [SerializeField, Header("壁")]
    private GameObject[] wall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < setMagicCircle.Length; ++i)
            setMagicCircle[i].SetActive(false);
        for (int i = 0; i < setEnemy.Length; ++i)
            setEnemy[i].SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MiddleKey()
    {
        this.gameObject.SetActive(false);
        magicCircle.SetActive(false);
        for (int i = 0; i < setMagicCircle.Length; ++i)
            setMagicCircle[i].SetActive(true);
        for (int i = 0; i < setEnemy.Length; ++i)
            setEnemy[i].SetActive(true);
        for (int i = 0; i < setEnemy.Length; ++i)
            wall[i].SetActive(false);
    }
}
