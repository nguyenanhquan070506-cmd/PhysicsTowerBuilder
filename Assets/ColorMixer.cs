using UnityEngine;

public class ColorMixer : MonoBehaviour
{
    private Renderer blockRenderer;
    private Color currentColor;
    private float lastMixTime = -1f;

    void Start()
    {
        blockRenderer = GetComponent<Renderer>();
        if (blockRenderer != null)
        {
            // Tạo bản sao material riêng cho từng khối để đổi màu không ảnh hưởng khối khác
            currentColor = blockRenderer.material.color;
        }
    }

    public Color GetCurrentColor()
    {
        return currentColor;
    }

    public void ApplyColor(Color newColor)
    {
        currentColor = newColor;
        if (blockRenderer != null)
        {
            blockRenderer.material.color = newColor;
            // Hỗ trợ chuẩn cho Unity 6 (URP)
            if (blockRenderer.material.HasProperty("_BaseColor"))
            {
                blockRenderer.material.SetColor("_BaseColor", newColor);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Chống trộn liên tục nhiều lần trong 1 tích tắc
        if (Time.time - lastMixTime < 0.3f) return;

        if (collision.gameObject.CompareTag("Block"))
        {
            ColorMixer otherMixer = collision.gameObject.GetComponent<ColorMixer>();
            if (otherMixer != null)
            {
                Color otherColor = otherMixer.GetCurrentColor();

                // Nếu 2 khối đã cùng màu thì bỏ qua
                if (IsSameColor(currentColor, otherColor)) return;

                Color mixedColor = MixPaintColors(currentColor, otherColor);

                // Cập nhật màu mới cho cả 2 khối chạm nhau
                ApplyColor(mixedColor);
                otherMixer.ApplyColor(mixedColor);

                lastMixTime = Time.time;
                otherMixer.lastMixTime = Time.time;
            }
        }
    }

    // Hàm trộn màu cho 4 màu cơ bản: Đỏ, Vàng, Xanh dương, Xanh lá
    Color MixPaintColors(Color c1, Color c2)
    {
        bool hasRed = IsRed(c1) || IsRed(c2);
        bool hasYellow = IsYellow(c1) || IsYellow(c2);
        bool hasBlue = IsBlue(c1) || IsBlue(c2);
        bool hasGreen = IsGreen(c1) || IsGreen(c2);

        // Các cặp trộn với màu Xanh lá (Block_Det)
        if (hasGreen && hasBlue) return new Color(0f, 0.85f, 0.85f);      // Xanh ngọc (Cyan)
        if (hasGreen && hasYellow) return new Color(0.6f, 0.95f, 0.1f);   // Xanh cốm (Lime)
        if (hasGreen && hasRed) return new Color(0.55f, 0.27f, 0.07f);    // Nâu gỗ (Brown)

        // Các cặp trộn giữa 3 màu gốc cũ
        if (hasYellow && hasBlue) return new Color(0.1f, 0.8f, 0.2f);     // Xanh lá
        if (hasRed && hasYellow) return new Color(1f, 0.5f, 0f);          // Cam
        if (hasRed && hasBlue) return new Color(0.6f, 0.1f, 0.9f);        // Tím

        // Các cặp màu đã pha sẵn khác -> hòa trộn trung bình
        return Color.Lerp(c1, c2, 0.5f);
    }

    bool IsRed(Color c) => c.r > 0.7f && c.g < 0.3f && c.b < 0.3f;
    bool IsYellow(Color c) => c.r > 0.7f && c.g > 0.7f && c.b < 0.3f;
    bool IsBlue(Color c) => c.r < 0.3f && c.g < 0.5f && c.b > 0.7f;
    bool IsGreen(Color c) => c.r < 0.35f && c.g > 0.65f && c.b < 0.35f;

    bool IsSameColor(Color a, Color b)
    {
        return Mathf.Abs(a.r - b.r) < 0.05f &&
               Mathf.Abs(a.g - b.g) < 0.05f &&
               Mathf.Abs(a.b - b.b) < 0.05f;
    }
}