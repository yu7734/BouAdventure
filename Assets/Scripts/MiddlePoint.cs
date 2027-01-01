using UnityEngine;

public class MiddlePoint : MonoBehaviour
{
    [SerializeField, Header("ñÇñ@êw")]
    private GameObject magicCircle;
    [SerializeField]
    private GameObject[] setMagicCircle;
    [SerializeField, Header("ìG")]
    private GameObject[] setEnemy;
    [SerializeField, Header("ï«")]
    private GameObject[] wall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < setMagicCircle.Length; ++i)
            setMagicCircle[i].SetActive(false);
        for (int i = 0; i < setEnemy.Length; ++i)
            setEnemy[i].SetActive(false);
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
