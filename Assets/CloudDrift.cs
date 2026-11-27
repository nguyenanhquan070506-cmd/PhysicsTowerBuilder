using UnityEngine;

public class CloudDrift : MonoBehaviour
{
    public float speed = 1.5f;  
    public float limitX = 45f;   

    void Update()
    {

        transform.Translate(Vector3.right * speed * Time.deltaTime);

       
        if (transform.position.x > limitX)
        {
            Vector3 pos = transform.position;
            pos.x = -limitX;
            transform.position = pos;
        }
    }
}