using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject startPanel;
    public GameObject howToPlayPanel; // Bảng hướng dẫn mới thêm
    public TextMeshProUGUI blocksText;
    public TextMeshProUGUI timerText;
    public GameObject endGamePanel;
    public TextMeshProUGUI resultText;
    public ParticleSystem winEffect;

    public bool isGameStarted = false;
    public bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (startPanel != null) startPanel.SetActive(true);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (blocksText != null) blocksText.gameObject.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (endGamePanel != null) endGamePanel.SetActive(false);
    }

    public void OpenHowToPlay()
    {
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    public void StartGame()
    {
        isGameStarted = true;

        if (startPanel != null) startPanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (blocksText != null) blocksText.gameObject.SetActive(true);
        if (timerText != null) timerText.gameObject.SetActive(true);

        BlockSpawner spawner = FindFirstObjectByType<BlockSpawner>();
        if (spawner != null) spawner.StartSpawning();
    }

    public void UpdateBlocks(int remaining)
    {
        if (blocksText != null)
            blocksText.text = "Blocks: " + remaining;
    }

    public void UpdateTimer(float timeRemaining, bool isCounting)
    {
        if (timerText == null) return;
        timerText.text = isCounting ? "Hold: " + timeRemaining.ToString("F1") + "s" : "";
    }

    public void ShowEndGame(bool isWin)
    {
        if (isGameOver) return;
        isGameOver = true;

        // Bắn pháo giấy nếu thắng
        if (isWin && winEffect != null) winEffect.Play();

        if (blocksText != null) blocksText.gameObject.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);

        if (endGamePanel != null) endGamePanel.SetActive(true);
        if (resultText != null)
        {
            resultText.text = isWin ? "YOU WIN!" : "GAME OVER!";
            resultText.color = isWin ? Color.green : Color.red;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit!"); 
    }
}