using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfiniteScroller : MonoBehaviour
{
    public FlyFlyFlyAway bird;
    // Start is called before the first frame update
    public float speed;
    public GameObject otherGround;
    private float startX;
    void Start()
    {
        startX = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (bird.alive)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
            if (otherGround.transform.position.x <= startX)
            {
                transform.position = new Vector3(
                    startX,
                    transform.position.y,
                    transform.position.z);
            }
        }
        
    }
}
