using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;


public class Player : MonoBehaviour
{
    public float upSpeed;


    AudioSource audioSource;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y > 7f)
        {
            FindAnyObjectByType<GameManager>().GameOver();
        }
    }

    private void FixedUpdate()
    {
        transform.Translate(0, upSpeed, 0);

    }

    private void OnMouseDown()
    {
        GameObject tempAudio = new GameObject("PopSound");
        AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
        tempSource.clip = audioSource.clip;
        tempSource.Play();
        Destroy(tempAudio, tempSource.clip.length);
        
        Destroy(gameObject);
        FindAnyObjectByType<ScoreManager>().AddScore(1);


        //ResetPosition();
    }




    /*private void ResetPosition()
    {
        float randomX=Random.Range(-2f,2f);
        transform.position=new Vector3(randomX,-6f,0);
    }*/
}
