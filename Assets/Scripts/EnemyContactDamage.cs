using UnityEngine;
public class EnemyContactDamage : MonoBehaviour
{
    public float damageAmount = 10f;
    public float damageInterval = 1f;
    private float nextDamageTime = 0f;

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                Health p = collision.gameObject.GetComponent<Health>();
                if (p != null)
                {
                    p.TakeDamage(damageAmount);
                    nextDamageTime = Time.time + damageInterval;
                }
            }
        }
    }
}