using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMomCODE : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject pipePrefab;
    public float maxHeight = 0.0f;
    public float minHeight = 0.0f;
    public float spawnInterval = 1.0f;
    private float spawnCountdown = 0.0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        spawnCountdown -= Time.deltaTime;
        if (spawnCountdown <= 0)
        {
            Instantiate(pipePrefab, new Vector3(transform.position.x, Random.Range(minHeight, maxHeight), 0.0f), Quaternion.identity);
            spawnCountdown = spawnInterval;
        }
    }
}
