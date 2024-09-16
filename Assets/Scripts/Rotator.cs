using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        // action needs to be smooth. and frame rate independent.
        // since deltaTime is a float representing the difference  in seconds sinc ethe last frame update eoccured, it will dynamically change its value based on the length of a frame.
        
        // Rotate the object on X, Y, and Z axes by specified amounts, adjusted for frame rate.
        transform.Rotate (new Vector3 (15, 30, 45) * Time.deltaTime);
    }
}
