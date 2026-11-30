using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int currentScore = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        Debug.Log("当前得分: " + currentScore);
    }
}