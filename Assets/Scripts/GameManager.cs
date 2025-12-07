

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
   public GameObject[] Balloon;

   public GameObject gameOverUI;

   public Transform spawnPoints;
   public float spawnRate;
   public float spawnRangeX;

   bool isGameover=false;
    void Start()
    {
        InvokeRepeating("SpawnBaloon",1f,spawnRate);
        
    }

    // Update is called once per frame
    void SpawnBaloon()
    {

        if(isGameover) return;
        Vector3 spawnPos=spawnPoints.position;
        spawnPos.x=Random.Range(-spawnRangeX,spawnRangeX);

        int i=Random.Range(0,Balloon.Length);
        Instantiate(Balloon[i],spawnPos,Quaternion.identity);
    }

    public void GameOver()
    
    {
        isGameover=true;
        CancelInvoke("SpawnBaloon");
        gameOverUI.SetActive(true);
    }



    public void Retry()
    {
        SceneManager.LoadScene("Game");
    }
    public  void Quit()
    {
        Application.Quit();
        Debug.Log("Quitting");
    }
    

}
