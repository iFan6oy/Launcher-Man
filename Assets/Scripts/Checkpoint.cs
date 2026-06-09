using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI WinLockTxt;
    [SerializeField] GameObject victoryCondition;
    [SerializeField] int gemsRequired = 7;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (CollectGem.gemCount >= gemsRequired)
        {
            if (victoryCondition != null) victoryCondition.SetActive(false);
            SceneManager.LoadScene("Win");
        }
        else
        {
            if (WinLockTxt != null)
            {
                WinLockTxt.text = $"Collect all gems before exiting! ({CollectGem.gemCount}/{gemsRequired})";
            }
            if (victoryCondition != null) victoryCondition.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (victoryCondition != null) victoryCondition.SetActive(false);
    }
}
