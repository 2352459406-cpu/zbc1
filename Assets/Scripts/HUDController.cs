using UnityEngine;
using TMPro;
public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI scoreText;
    private Health playerHealth;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerHealth = p.GetComponent<Health>();
    }

    void Update()
    {
        if (playerHealth != null && healthText != null)
            healthText.text = "HP: " + playerHealth.currentHealth.ToString("0");
        if (GameManager.Instance != null && scoreText != null)
            scoreText.text = "SCORE: " + GameManager.Instance.currentScore;
    }
}