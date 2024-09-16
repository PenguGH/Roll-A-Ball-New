using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Reference to the player GameObject.
    public GameObject player;

    // The distance between the camera and the player.
    private Vector3 offset;

    // Start is called before the first frame update
    void Start()
    {
        // calculate camera immediately only once
        // Calculate the initial offset between the camera's position and the player's position.
        offset = transform.position - player.transform.position;
    }

    // Update is called once per frame
    // LateUpdate is called once per frame after all Update functions have been completed.
    void LateUpdate()
    {
        // now when move character, the frame before displaying the camera GameObject is moved to a new positon aligned with the player before it is displayed.
        // same as if its the child but now its only matching the position and not the rotation of the sphere

        // now camera wont be set, until the player has moved for that frame
        // Maintain the same offset between the camera and player throughout the game.
        transform.position = player.transform.position + offset;
    }
}
