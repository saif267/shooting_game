using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float horizontalInput;

    public float speed = 15f;

    public GameObject projectilePrefab;

    public float boundary = 18f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

  // Update is called once per frame
  void Update()
  {
    horizontalInput = Input.GetAxis("Horizontal");
    transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);

    // if (transform.position.x <xRange)
    //{
    //  transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
    //}
    float clampedX = Math.Clamp(transform.position.x, -boundary, boundary);
    transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);


    if (Input.GetKeyDown(KeyCode.Space))
    {
      Instantiate(projectilePrefab,transform.position,projectilePrefab.transform.rotation);
        }
    }
}
