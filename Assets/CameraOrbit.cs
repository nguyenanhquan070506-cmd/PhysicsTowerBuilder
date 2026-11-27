using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Vector3 target = new Vector3(0, 4, 0); 
    public float distance = 16f;
    public float sensitivity = 4f;

    private float yaw = 0f;
    private float pitch = 20f;

    void LateUpdate()
    {
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity;
            pitch = Mathf.Clamp(pitch, 5f, 75f); 
        }

       
        distance -= Input.GetAxis("Mouse ScrollWheel") * 5f;
        distance = Mathf.Clamp(distance, 8f, 25f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = target + rotation * new Vector3(0, 0, -distance);
        transform.LookAt(target);
    }
}