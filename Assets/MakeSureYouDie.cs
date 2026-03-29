using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MakeSureYouDie : MonoBehaviour
{
    public FlyFlyFlyAway bird;
    public float startY;
    private float endY;
    public float speed;
    private RectTransform rect;
    void Start()
    {
        rect = GetComponent<RectTransform>();
        endY = rect.position.y;
        rect.position = new Vector3(rect.position.x, startY, 0.0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (!bird.alive && rect.position.y < endY)
        {
            rect.position += Vector3.up * speed;
        }
    }
}
