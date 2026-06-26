using UnityEngine;

public class PCObjectController : MonoBehaviour
{
    public float moveSpeed = 10.0f; 
    public float rotationSpeed = 500.0f;
    private Animator anim; 

    // 用来倒计时的“动作锁”，防止攻击播到一半被待机动作打断
    private float actionLockTimer = 0f; 

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 倒计时递减
        if (actionLockTimer > 0)
        {
            actionLockTimer -= Time.deltaTime;
        }

        // 1. WASD 平移逻辑（随时可以移动）
        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");     
        Vector3 movement = new Vector3(horizontal, 0, vertical) * moveSpeed * Time.deltaTime;
        transform.Translate(movement, Space.Self);

        // 鼠标右键旋转逻辑
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X");
            transform.Rotate(Vector3.up, -mouseX * rotationSpeed * Time.deltaTime, Space.World);
        }

        // ============ J攻击 和 K跳跃 ============
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (anim != null) anim.Play("Attack01"); // 播放攻击动作
            actionLockTimer = 1.0f; // 锁定动画 1 秒钟（根据动作长短可改）
        }
        else if (Input.GetKeyDown(KeyCode.K))
        {
            if (anim != null) anim.Play("JumpUp"); // 播放跳跃动作
            actionLockTimer = 1.0f; // 锁定动画 1 秒钟
        }
        // ============ 走路和待机 ============
        // 只有当没有在攻击或跳跃（锁定解除）时，才接管普通的走和停
        else if (actionLockTimer <= 0) 
        {
            if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
            {
                if (anim != null) anim.Play("WalkForward"); 
            }
            else
            {
                if (anim != null) anim.Play("Idle01"); 
            }
        }
    }
}