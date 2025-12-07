using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pasueMenu;
    public void Pause()
    {
        Time.timeScale=0;
        pasueMenu.SetActive(true);
    }

    public void Play()
    {
        Time.timeScale=1;
        pasueMenu.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Quit!!");
    }
}
