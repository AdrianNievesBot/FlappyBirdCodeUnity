using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PipeThingyCode : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed;
    public float deleteX;
    public AudioClip dingAudio;
    private FlyFlyFlyAway bird;
    private AudioSource audioSource;
    void Start()
    {
        bird = FindAnyObjectByType(typeof(FlyFlyFlyAway));
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (bird.alive)
        {    
            transform.position += Vector3.left * speed * Time.deltaTime;
            if (transform.position.x <= deleteX)
            {
                Destroy(gameObject);
                
            }
        }    
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bird"))
        {
            GlObAlStUfF.score = GlObAlStUfF.score + 1;
            Debug.Log(GlObAlStUfF.score);
            audioSource.PlayOneShot(dingAudio);
        }
    }
}
