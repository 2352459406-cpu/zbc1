using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class PlayerActionController : MonoBehaviour
{
    [Header("移动与旋转")]
    public float walkSpeed = 6f;
    public float rotationSpeed = 300f;

    [Header("加减速缓冲 (数值越大，惯性越强)")]
    public float accelerationTime = 0.15f; // 起步缓冲时间 (0.15秒达到最大速度)
    public float decelerationTime = 0.25f; // 刹车缓冲时间 (松开W后，0.25秒才完全停下)
    public float airControlMultiplier = 2f; // 空中惯性更大（模拟难以控制）

    [Header("跳跃参数")]
    public float jumpForce = 6f;

    [Header("蓄力冲刺")]
    public float maxChargeTime = 1.5f;
    public float minDashSpeed = 10f;
    public float maxDashSpeed = 25f;
    public float dashCooldown = 1f;
    public float bufferTime = 0.2f;
    public Image chargeBar;

    private Rigidbody rb;
    private float currentSpeed; // 当前速度
    private float smoothVelocity = 0f; // 【关键】SmoothDamp 专属的缓冲变量

    private bool isGrounded;
    private bool isCharging;
    private bool isDashing;
    private float chargeTimer;
    private float cooldownTimer;
    private float bufferTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        if (chargeBar != null) chargeBar.fillAmount = 0;
    }

    void Update()
    {
        // 1. 射线检测地面
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;
        if (bufferTimer > 0) bufferTimer -= Time.deltaTime;

        // 2. 处理旋转
        if (!isDashing && !isCharging)
        {
            float h = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(h) > 0.01f)
            {
                Quaternion targetRot = transform.rotation * Quaternion.Euler(0, h * rotationSpeed * Time.deltaTime, 0);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 0.5f);
            }
        }

        // 3. 处理跳跃
        if (isGrounded && Input.GetKeyDown(KeyCode.LeftShift) && !isCharging && !isDashing)
        {
            rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
        }

        // 4. 处理蓄力与冲刺
        HandleChargeAndDash();

        // 5. UI 进度条更新
        if (chargeBar != null)
            chargeBar.fillAmount = isCharging ? (chargeTimer / maxChargeTime) : 0;
    }

    void FixedUpdate()
    {
        rb.angularVelocity = Vector3.zero;

        if (isDashing)
        {
            rb.velocity = Vector3.Lerp(rb.velocity, Vector3.zero, 3f * Time.fixedDeltaTime);
            if (rb.velocity.magnitude < 1f) isDashing = false;
            return;
        }

        // W/S 输入
        float v = Input.GetAxisRaw("Vertical");
        float targetSpeed = v * walkSpeed;

        // 【核心逻辑】计算平滑缓冲时间
        float smoothTime = (Mathf.Abs(v) > 0.1f) ? accelerationTime : decelerationTime;

        // 如果是在空中，惯性变大（缓冲时间变长，让你感觉有点飘）
        if (!isGrounded) smoothTime *= airControlMultiplier;

        // 使用 Mathf.SmoothDamp 实现极其丝滑的起步和刹车
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref smoothVelocity, smoothTime);

        Vector3 moveDir = transform.forward * currentSpeed;
        rb.velocity = new Vector3(moveDir.x, rb.velocity.y, moveDir.z);
    }

    void HandleChargeAndDash()
    {
        if (isDashing) return;

        if (isGrounded)
        {
            if (bufferTimer > 0 && cooldownTimer <= 0)
            {
                StartDash(chargeTimer);
                bufferTimer = 0;
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space) && cooldownTimer <= 0)
            {
                isCharging = true;
                chargeTimer = 0;
            }

            if (isCharging)
            {
                chargeTimer += Time.deltaTime;
                if (chargeTimer > maxChargeTime) chargeTimer = maxChargeTime;

                if (Input.GetKeyUp(KeyCode.Space))
                {
                    isCharging = false;
                    StartDash(chargeTimer);
                }
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Space)) bufferTimer = bufferTime;
            if (isCharging) isCharging = false;
        }
    }

    void StartDash(float currentCharge)
    {
        isDashing = true;
        cooldownTimer = dashCooldown;
        float chargePercent = currentCharge / maxChargeTime;
        float finalDashSpeed = Mathf.Lerp(minDashSpeed, maxDashSpeed, chargePercent);
        rb.velocity = transform.forward * finalDashSpeed + Vector3.up * rb.velocity.y;
    }
}