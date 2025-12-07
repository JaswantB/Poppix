using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] public GameObject mainMenu;

    AudioSource audioSource;

    public void Awake()
    {
        audioSource=GetComponent<AudioSource>();
    }
    public void Play()
    {
         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
         audioSource.Play();
    }

   public void Quit()
    {
        Application.Quit();
        audioSource.Play();
        Debug.Log("Quit Application!!");
    }
}

