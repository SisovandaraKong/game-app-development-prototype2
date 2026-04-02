using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectCollisionsX : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);       // Destroy the Dog
        Destroy(other.gameObject); // Destroy the Ball it hit
    }
}
