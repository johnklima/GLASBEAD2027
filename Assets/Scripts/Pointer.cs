using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Pointer : MonoBehaviour
{

    Vector3 centerOfWorld = Vector3.zero;
    Vector3 stretchyZ = Vector3.forward;
    float radius = 10.0f;
    Vector3 prevpos = Vector3.zero; 

    // Update is called once per frame
    void Update()
    {  
        
        return;
        /*

        // Convert screen mouse position to world position
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Calculate direction from target to mouse
        Vector3 direction = mouseWorldPos - centerOfWorld;

        // Clamp the direction to the max radius
        Vector3 clampedDirection = Vector2.ClampMagnitude(direction, radius);

        // Update cursor position
        transform.position = centerOfWorld + clampedDirection;
        */

        //where ever the cursor is, find the position on the globe
        //yeah, an extra raycast...
        //raycast again on the invisible sphere and place the "cursor" there
        RaycastHit hit;
        int layerMask = LayerMask.GetMask("Globe");
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out hit, 100, layerMask))
        {
            transform.position = hit.point;

            if (Input.GetMouseButton(0))
            {
                transform.localScale = Vector3.one * 0.3f + stretchyZ;
            }
            else 
            {
                transform.localScale = Vector3.one * 0.1f + stretchyZ;
            }
        }       


    }
}
