using UnityEngine;
using UnityEngine.SceneManagement;
using Title;

public class SceneLoader : MonoBehaviour
{
    public void LoadMainScene()
    {
        SceneManager.LoadSceneAsync("Main");
    }

    public void LoadTitleScene()
    {
        SceneManager.LoadSceneAsync("Title");
    }
}
