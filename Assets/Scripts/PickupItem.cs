using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [Header("回血数值")]
    public float healAmount = 20f; // 碰到这个血包能回多少血

    // 当有物体进入触发区域时
    void OnTriggerEnter(Collider other)
    {
        // 如果进来的是玩家
        if (other.CompareTag("Player"))
        {
            // 找到玩家身上的 Health 组件
            Health playerHealth = other.GetComponent<Health>();

            if (playerHealth != null)
            {
                // 调用回血方法
                playerHealth.Heal(healAmount);
                Debug.Log("玩家吃了血包，回了 " + healAmount + " 点血！");

                // 销毁血包自己
                Destroy(gameObject);
            }
        }
    }
}