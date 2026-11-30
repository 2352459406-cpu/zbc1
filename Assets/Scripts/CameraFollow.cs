using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform target;

    [Header("镜头参数")]
    public float distance = 7f;      // 镜头离角色多远
    public float height = 4f;        // 镜头有多高
    public float smoothSpeed = 5f;   // 位置移动的平滑度
    public float rotationSmoothSpeed = 5f; // 旋转的平滑度（防止转圈太快镜头晕眩）

    void LateUpdate()
    {
        if (target == null) return;

        // 1. 计算目标位置：主角的正后方 (forward 的反方向)，并抬高一点
        Vector3 targetPosition = target.position - target.forward * distance + target.up * height;

        // 2. 平滑移动摄像机位置 (使用 Lerp)
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

        // 3. 计算看向主角的旋转
        // 我们看向主角头部偏上一点的位置，视觉效果更好
        Vector3 lookAtPosition = target.position + Vector3.up * 1f;
        Quaternion targetRotation = Quaternion.LookRotation(lookAtPosition - transform.position);

        // 4. 平滑旋转摄像机 (使用 Slerp)
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothSpeed * Time.deltaTime);
    }
}