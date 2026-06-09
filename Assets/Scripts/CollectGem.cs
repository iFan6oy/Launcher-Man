using UnityEngine;
using TMPro;

public class CollectGem : MonoBehaviour
{
    public static int gemCount = 0;
    public TextMeshProUGUI gemCounter;
    [SerializeField] private int totalGems = 7;

    private void Awake()
    {
        // Statics survive scene loads; reset so every run starts fresh.
        gemCount = 0;
    }

    private void Start()
    {
        UpdateGUI();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Gem"))
        {
            gemCount++;
            Destroy(other.gameObject);
            UpdateGUI();
        }
    }

    private void UpdateGUI()
    {
        if (gemCounter != null)
        {
            gemCounter.text = $"{gemCount} / {totalGems}";
        }
    }
}
