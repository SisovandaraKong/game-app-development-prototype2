using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    private float fireRate = 1.0f; // Wait 1 second
    private float nextFire = 0;

    // Update is called once per frame
    void Update()
    {
        // Check for space press AND check if current time is greater than next allowed fire time
        if (Input.GetKeyDown(KeyCode.Space) && Time.time > nextFire)
        {
            nextFire = Time.time + fireRate; // Set the next allowed time
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
        }
    }
}
