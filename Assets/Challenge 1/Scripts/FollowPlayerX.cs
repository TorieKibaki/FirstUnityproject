using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    private Vector3 offset;

    void Start()
    {
        // Fixed offset based on camera's position relative to the plane
        offset = new Vector3(30, 0, 10);
    }

    void LateUpdate()
    {
        // Keeps the camera at a fixed offset from the plane
        transform.position = plane.transform.position + offset;
    }
}
