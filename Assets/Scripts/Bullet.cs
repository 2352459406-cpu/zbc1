using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 20f;

    // 注意：把 Collision 改成了 Collider，方法名改成了 OnTriggerEnter
    void OnTriggerEnter(Collider other)
    {
        // 如果打中敌人
        if (other.CompareTag("Enemy"))
        {
            Health enemyHealth = other.GetComponent<Health>();
            if (enemyHealth != null) enemyHealth.TakeDamage(damage);
            if (GameManager.Instance != null) GameManager.Instance.AddScore(10);
            Destroy(gameObject);
        }
        // 如果打中墙壁（只要不是玩家自己，就销毁）
        else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}