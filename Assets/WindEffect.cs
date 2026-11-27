using UnityEngine;

public class WindEffect : MonoBehaviour
{
    public float windStrength = 1.5f;             
    public float minWindHeight = 4f;              
    public Vector3 windDirection = Vector3.right; 

    void FixedUpdate()
    {
        
        if (UIManager.Instance != null && (!UIManager.Instance.isGameStarted || UIManager.Instance.isGameOver))
            return;

        
        Rigidbody[] allBodies = FindObjectsByType<Rigidbody>(FindObjectsSortMode.None);

        foreach (Rigidbody rb in allBodies)
        {
           
            if (rb.CompareTag("Block") && !rb.isKinematic && rb.transform.position.y > minWindHeight)
            {
                rb.AddForce(windDirection.normalized * windStrength, ForceMode.Force);
            }
        }
    }
}