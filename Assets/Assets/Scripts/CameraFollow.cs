using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // the player
    public Vector3 offset = new Vector3(0, 3, -5);
    public float smoothSpeed = 5f;
    public float minDistance = 1f; // min distance from player
    public LayerMask obstacleMask; // walls/layers to detect collisions

    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;
        Vector3 direction = desiredPosition - target.position;
        float distance = direction.magnitude;

        // Check for obstacles
        if (Physics.Raycast(target.position, direction.normalized, out RaycastHit hit, distance, obstacleMask))
        {
            desiredPosition = hit.point - direction.normalized * 0.3f; // offset a little from wall
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1.5f); // look at player's head
    }
}
