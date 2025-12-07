using UnityEngine;

public class Obstacle : MonoBehaviour
{

    public float upSpeed;

    AudioSource audioSource;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }


    private void FixedUpdate()
    {
        transform.Translate(0, upSpeed, 0);

    }

    private void OnMouseDown()
    {

        audioSource.Play();
        Destroy(gameObject, audioSource.clip.length);

        FindAnyObjectByType<GameManager>().GameOver();

    }


}
