using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{

    public GameObject[] AnimalPrefabs;
    private float spawnRangeX = 20;
    private float spawnPosZ = 20;

    private float startdelay = 2;

    private float SpawnInterval = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnRandaomAnimal", startdelay, SpawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    void SpawnRandaomAnimal()
    {
            int animalIndex = UnityEngine.Random.Range(0, AnimalPrefabs.Length);
            Vector3 spawnPos = new Vector3(UnityEngine.Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);

            Instantiate(AnimalPrefabs[animalIndex], spawnPos, Quaternion.Euler(0, 180, 0));
        
    }
}
