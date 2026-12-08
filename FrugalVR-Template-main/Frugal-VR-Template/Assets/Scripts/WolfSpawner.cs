using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WolfSpawner : MonoBehaviour
{
    public GameObject wolf;
    public List<Transform> spawnPoints = new List<Transform>();
    private int spawnCount = 0;
    private int maxCount = 7;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnWolf", 0f, 4f);
    }

    // Update is called once per frame
    void SpawnWolf()
    {
        int num = UnityEngine.Random.Range(1, 3);
        if (num == 1)
        {
            Debug.Log("rightwolf");
            Instantiate(wolf, spawnPoints[0].position, spawnPoints[0].rotation);
            spawnCount++;
        }
        else if (num == 2)
        {
            Debug.Log("leftwolf");
            Instantiate(wolf, spawnPoints[1].position, spawnPoints[1].rotation);
            spawnCount++;
        }
        if (spawnCount >= maxCount)
        {
            CancelInvoke("SpawnWolf");
        }
        
    }
}
