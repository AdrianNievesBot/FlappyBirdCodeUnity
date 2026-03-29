using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FlyFlyFlyAway : MonoBehaviour
{
    public float jumpForce = 40.0f;
    public float rotationMultiplier = 30.0f;
    public AudioClip flapAudio;
    public AudioClip bangAudio;
    public Image getflashbanged;
    public float flashspeed = 1.0f;
    public bool alive = true;
    private Rigidbody2D rb;
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {   
        getflashbanged.color = new Color(1.0f, 1.0f, 1.0f, Mathf.MoveTowards(getflashbanged.color.a, 0.0f, flashspeed * Time.deltaTime));
        if (alive && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector3(0.0f, jumpForce, 0.0f);
            audioSource.PlayOneShot(flapAudio);
        }
        transform.rotation = Quaternion.Euler(0.0f, 0.0f, rb.velocity.y * rotationMultiplier);
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Pipe") || other.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Dead :{");
            audioSource.PlayOneShot(bangAudio);
            alive = false;
            getflashbanged.color = new Color(1.0f, 1.0f, 1.0f);
        }
    }
    
}
