using UnityEngine;
public class Health : MonoBehaviour
{
    public bool isPlayer = false;
    public float maxHealth = 100f;
    public float currentHealth;
    void Start() { currentHealth = maxHealth; }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Destroy(gameObject);
    }
    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }
}