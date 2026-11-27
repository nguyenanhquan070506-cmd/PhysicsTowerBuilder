using UnityEngine;

public class WinZone : MonoBehaviour
{
    public float holdTime = 3f; // Thời gian cần đứng vững (3 giây)
    private float timer = 0f;
    private bool hasStableBlock = false;

    void OnTriggerStay(Collider other)
    {
        if (UIManager.Instance != null && UIManager.Instance.isGameOver) return;

        if (other.CompareTag("Block"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            // Chỉ tính khi khối đã thả (!isKinematic) VÀ đang đứng yên (tốc độ < 0.5)
            if (rb != null && !rb.isKinematic && rb.linearVelocity.magnitude < 0.5f)
            {
                hasStableBlock = true;
            }
        }
    }

    void FixedUpdate()
    {
        if (UIManager.Instance != null && (!UIManager.Instance.isGameStarted || UIManager.Instance.isGameOver))
            return;

        if (hasStableBlock)
        {
            timer += Time.fixedDeltaTime;
            float timeLeft = Mathf.Max(0f, holdTime - timer);

            if (UIManager.Instance != null)
                UIManager.Instance.UpdateTimer(timeLeft, true);

            if (timer >= holdTime)
            {
                if (UIManager.Instance != null)
                    UIManager.Instance.ShowEndGame(true);
            }
        }
        else
        {
            // Nếu không có khối nào đứng vững -> reset bộ đếm và ẩn chữ Hold
            if (timer > 0f)
            {
                timer = 0f;
                if (UIManager.Instance != null)
                    UIManager.Instance.UpdateTimer(0f, false);
            }
        }

        // Reset cờ cho khung hình vật lý tiếp theo
        hasStableBlock = false;
    }
}