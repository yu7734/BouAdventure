using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StorySceneManager : MonoBehaviour
{
    [SerializeField,Header("決定音")]
    private GameObject decideSE;
    private bool isStart;
    private Fade fade;
    [SerializeField]
    private GameObject fadeObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isStart = false;
        fade = FindObjectOfType<Fade>();
        fade.FadeStart(StoryStart);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void StoryStart()
    {
        isStart = true;
    }

    private void ChangeScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentIndex + 1;
        if (nextScene < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextScene);
        else
            SceneManager.LoadScene("Title");
    }

    public void OnSpacePush(InputAction.CallbackContext context)
    {
        if(!context.performed && isStart)
        {
            fadeObject.SetActive(true);
            fade.FadeStart(ChangeScene);
            isStart = false;
            Instantiate(decideSE);
        }
    }

    public void NextButton()
    {
        if(isStart)
        {
            fadeObject.SetActive(true);
            fade.FadeStart(ChangeScene);
            isStart = false;
            Instantiate(decideSE);
        }
    }
}
