using UnityEngine;

public class KillZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Block"))
        {
            Destroy(other.gameObject);
            if (UIManager.Instance != null)
                UIManager.Instance.ShowEndGame(false);
        }
    }
}