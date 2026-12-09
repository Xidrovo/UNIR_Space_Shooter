using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private float cameraSpeed = 5f;
    [SerializeField] private Vector3 moveDirection = Vector2.up;

    private void LateUpdate()
    {
        transform.position += moveDirection * cameraSpeed * Time.deltaTime;
    }
}
