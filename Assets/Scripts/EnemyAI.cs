using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("巡逻设置")]
    public float patrolSpeed = 2f;       // 巡逻时的速度
    public float patrolRange = 5f;       // 巡逻范围（以出生点为中心）
    private Vector3 startPosition;       // 出生点
    private Vector3 patrolTarget;        // 当前巡逻目标点

    [Header("寻敌与追击")]
    public float chaseRange = 8f;        // 寻敌范围（玩家进入这个距离就会追）
    public float chaseSpeed = 4f;        // 追击时的速度（比巡逻快）

    private Transform player;

    void Start()
    {
        // 自动寻找玩家
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        // 记录出生点，并设定第一个巡逻目标
        startPosition = transform.position;
        SetNewPatrolTarget();
    }

    void Update()
    {
        if (player == null) return;

        // 计算与玩家的距离
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseRange)
        {
            // 【发现玩家】进入追击状态
            transform.position = Vector3.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            // 面向玩家
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
        else
        {
            // 【未发现玩家】进入巡逻状态
            transform.position = Vector3.MoveTowards(transform.position, patrolTarget, patrolSpeed * Time.deltaTime);

            // 如果在巡逻时走动了，也让它面朝移动方向
            if (Vector3.Distance(transform.position, patrolTarget) > 0.1f)
            {
                transform.LookAt(new Vector3(patrolTarget.x, transform.position.y, patrolTarget.z));
            }

            // 如果到达了随机目标点，就重新找一个点
            if (Vector3.Distance(transform.position, patrolTarget) < 0.5f)
            {
                SetNewPatrolTarget();
            }
        }
    }

    // 在出生点附近找一个随机点巡逻
    void SetNewPatrolTarget()
    {
        Vector2 randomCircle = Random.insideUnitCircle * patrolRange;
        patrolTarget = startPosition + new Vector3(randomCircle.x, 0, randomCircle.y);
    }

    // 【神技】在 Scene 窗口画出寻敌范围（黄色）和巡逻范围（蓝色）
    void OnDrawGizmosSelected()
    {
        // 画寻敌范围（黄色球）
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        // 画巡逻范围（蓝色球）
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(Application.isPlaying ? startPosition : transform.position, patrolRange);
    }
}