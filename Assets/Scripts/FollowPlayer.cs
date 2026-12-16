
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    private Vector3 offset;

    void Start()
    {
        offset = new Vector3(0f, 4f, -8f);
    }

    void LateUpdate()
    {
        // Calculate camera position based on car rotation
        Vector3 cameraPosition = transform.position + transform.rotation * offset;

        // Move camera behind the car
        Camera.main.transform.position = cameraPosition;

        // Make camera look at the car
        Camera.main.transform.LookAt(transform.position);
    }
}
