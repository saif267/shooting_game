using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAnimalsOutOfBounds : MonoBehaviour
{
    private float upperBound = 50f;   // in front of the player
    private float lowerBound = -40f;  // behind the player

    void Update()
    {
        // Destroy if too far forward (like projectiles)
        if (transform.position.z > upperBound)
        {
            Destroy(gameObject);
        }
        // Destroy if animals pass behind the player
        else if (transform.position.z < lowerBound)
        {
            Debug.Log("Animal passed the player! Destroyed.");
            Destroy(gameObject);
        }
    }
}
