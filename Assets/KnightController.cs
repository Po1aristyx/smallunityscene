using UnityEngine;

public class KnightController : MonoBehaviour
{
    public float moveSpeed = 10.0f; 
    private Animator anim; 

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");     
        
        Vector3 movement = new Vector3(horizontal, 0, vertical) * moveSpeed * Time.deltaTime;
        transform.Translate(movement, Space.Self);

        // ============ 骑士的专属动作驱动 (疯狂摆手大法) ============
        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
        {
            // 如果在移动，让原本的待机动作播放速度变成 5 倍！（疯狂摆手）
            if (anim != null) anim.speed = 5.0f; 
        }
        else
        {
            // 停下来了，恢复正常速度
            if (anim != null) anim.speed = 1.0f; 
        }
    }
}