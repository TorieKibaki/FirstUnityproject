using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public float speed = 15f;
    public float rotationSpeed = 100f;
    public float verticalInput;

    void Update()
    {
        // Get the user's vertical input (Up/Down arrow keys or W/S)
        verticalInput = Input.GetAxis("Vertical");

        // Move the plane forward at a constant rate (scaled by deltaTime)
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Tilt the plane up/down based on user input
        transform.Rotate(Vector3.right * -verticalInput * rotationSpeed * Time.deltaTime);


    }
}
