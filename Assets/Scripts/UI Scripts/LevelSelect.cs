using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    public void backToMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void loadLevel1()
    {
       SceneManager.LoadScene(4);
    }

    public void loadLevel2()
    {
        SceneManager.LoadScene(5);
    }

    public void loadLevel3()
    {
        SceneManager.LoadScene(6);
    }

    public void loadLevel4()
    {
        SceneManager.LoadScene(7);
    }

    public void loadLevel5()
    {
        SceneManager.LoadScene(8);
    }

    public void loadLevel6()
    {
        SceneManager.LoadScene(9);
    }
}
