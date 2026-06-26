using UnityEngine;
using UnityEngine.Video;

public class PhysicsVideoTrigger : MonoBehaviour
{
    public VideoPlayer myVideoPlayer;

    private void OnTriggerEnter(Collider other)
    {
        // 终极版：不管是谁，只要碰到了我的超大结界，立刻播放视频！
        if (myVideoPlayer != null && !myVideoPlayer.isPlaying)
        {
            myVideoPlayer.Play();
            Debug.Log("碰撞结界被触发！视频开始播放！");
        }
    }
}