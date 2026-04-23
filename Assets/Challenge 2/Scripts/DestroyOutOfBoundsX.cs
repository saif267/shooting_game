using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBoundsX : MonoBehaviour
{
    private float distanceLimit = 60f;  // how far forward dogs can run
    private float yLimit = -5f;         // how low balls can fall

    private Vector3 startPos;

    void Start()
    {
        // Remember where the object started
        startPos = transform.position;
    }

    void Update()
    {
        // 1. Check distance travelled in forward direction (works for dogs regardless of rotation)
        float forwardDistance = Vector3.Dot(transform.position - startPos, transform.forward);

        if (forwardDistance > distanceLimit)
        {
            Destroy(gameObject);
        }
        // 2. Check if object (like a ball) fell below the ground
        else if (transform.position.y < yLimit)
        {
            Destroy(gameObject);
        }
    }
}