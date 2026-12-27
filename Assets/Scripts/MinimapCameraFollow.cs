
using UnityEngine;

public class MinimapCameraFollow : MonoBehaviour
{
    public Transform player;

    public float height = 30f;

    [Header("Map Settings")]
    public bool rotateWithPlayer = true;

    void LateUpdate()
    {
        if (player == null)
            return;

        // Follow the car's position
        transform.position = new Vector3(
            player.position.x,
            player.position.y + height,
            player.position.z
        );

        // Rotate the map according to the car's direction
        Vector3 mapUpDirection = Vector3.forward;

        if (rotateWithPlayer)
        {
            mapUpDirection = Vector3.ProjectOnPlane(
                player.forward,
                Vector3.up
            ).normalized;
        }

        if (mapUpDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(
                Vector3.down,
                mapUpDirection
            );
        }
    }
}
