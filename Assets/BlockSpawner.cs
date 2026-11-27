using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject[] blockPrefabs;
    public float spawnHeight = 10f;
    public int maxBlocks = 15;

    private GameObject currentBlock;
    private Rigidbody currentRb;
    private int blocksRemaining;
    private LineRenderer dropLine;

    void Start()
    {
        blocksRemaining = maxBlocks;
        SetupDropLine();
    }

    void SetupDropLine()
    {
     
        dropLine = gameObject.AddComponent<LineRenderer>();
        dropLine.startWidth = 0.08f;
        dropLine.endWidth = 0.08f;
        dropLine.material = new Material(Shader.Find("Sprites/Default"));
        dropLine.startColor = Color.yellow;
        dropLine.endColor = new Color(1, 1, 0, 0.2f);
        dropLine.enabled = false;
    }

    public void StartSpawning()
    {
        if (UIManager.Instance != null) UIManager.Instance.UpdateBlocks(blocksRemaining);
        Invoke(nameof(SpawnNewBlock), 0.1f);
    }

    void Update()
    {
        if (UIManager.Instance != null && (!UIManager.Instance.isGameStarted || UIManager.Instance.isGameOver))
        {
            dropLine.enabled = false;
            return;
        }
        if (currentBlock == null)
        {
            dropLine.enabled = false;
            return;
        }

      
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane spawnPlane = new Plane(Vector3.up, new Vector3(0, spawnHeight, 0));

        if (spawnPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            hitPoint.x = Mathf.Clamp(hitPoint.x, -4f, 4f);
            hitPoint.z = Mathf.Clamp(hitPoint.z, -4f, 4f);
            currentBlock.transform.position = hitPoint;
        }

      
        dropLine.enabled = true;
        Vector3 startPos = currentBlock.transform.position;
        Vector3 endPos = startPos + Vector3.down * 15f;
        if (Physics.Raycast(startPos, Vector3.down, out RaycastHit hit, 20f))
        {
            endPos = hit.point;
        }
        dropLine.SetPosition(0, startPos);
        dropLine.SetPosition(1, endPos);

      
        if (Input.GetKeyDown(KeyCode.Q)) currentBlock.transform.Rotate(0, -45f, 0);
        if (Input.GetKeyDown(KeyCode.E)) currentBlock.transform.Rotate(0, 45f, 0);


        if (Input.GetMouseButtonDown(0))
        {
            DropBlock();
        }
    }

    void SpawnNewBlock()
    {
        if (UIManager.Instance != null && UIManager.Instance.isGameOver) return;
        if (blocksRemaining <= 0 || blockPrefabs.Length == 0) return;

    
        int randomIndex = Random.Range(0, blockPrefabs.Length);
        currentBlock = Instantiate(blockPrefabs[randomIndex], new Vector3(0, spawnHeight, 0), Quaternion.identity);
        currentRb = currentBlock.GetComponent<Rigidbody>();
        currentRb.isKinematic = true;
    }

    void DropBlock()
    {
        currentRb.isKinematic = false;
        currentBlock = null;
        dropLine.enabled = false;
        blocksRemaining--;

        if (UIManager.Instance != null) UIManager.Instance.UpdateBlocks(blocksRemaining);

        if (blocksRemaining > 0)
            Invoke(nameof(SpawnNewBlock), 1.0f);
        else
            Invoke(nameof(CheckOutOfBlocks), 4.5f);
    }

    void CheckOutOfBlocks()
    {
        if (UIManager.Instance != null && !UIManager.Instance.isGameOver)
            UIManager.Instance.ShowEndGame(false);
    }
}