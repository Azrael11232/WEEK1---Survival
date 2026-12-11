using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;

    public float distance = 6f;
    public float height = 3f;
    public float sensitivity = 3f;

    float rotationX = 20f;
    float rotationY = 0f;

    void Update()
    {
        if(Time.timeScale == 0)
            return;

        rotationY += Input.GetAxis("Mouse X") * sensitivity;
        rotationX -= Input.GetAxis("Mouse Y") * sensitivity;
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);

        transform.position = player.position - transform.forward * distance + Vector3.up * height;
    }
}
