using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBoundsX : MonoBehaviour
{
    private float leftLimit = -30; // Change this to negative
    private float bottomLimit = -5;

    void Update()
    {
        // 1. If it's a DOG going too far left
        if (transform.position.x < leftLimit)
        {
            Destroy(gameObject); // Just destroy the dog, no Game Over here!
        }
        // 2. If it's a BALL hitting the ground
        else if (transform.position.y < bottomLimit)
        {
            Debug.Log("Game Over!"); // Only the ball hitting the ground is Game Over
            Destroy(gameObject);
        }
    }
}
