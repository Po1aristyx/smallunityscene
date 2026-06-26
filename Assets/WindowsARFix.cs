using UnityEngine;
using Vuforia;

// 监听摄像头的扫描状态
public class WindowsARFix : MonoBehaviour, ITrackableEventHandler
{
    private TrackableBehaviour mTrackableBehaviour;
    
    [Header("把装满大山和特效的空物体拖到这里")]
    public GameObject myARModels; 

    void Start()
    {
        mTrackableBehaviour = GetComponent<TrackableBehaviour>();
        if (mTrackableBehaviour)
        {
            mTrackableBehaviour.RegisterTrackableEventHandler(this);
        }
        // 游戏刚开始，摄像头没扫到图，强制关机隐身
        if (myARModels != null) myARModels.SetActive(false);
    }

    public void OnTrackableStateChanged(TrackableBehaviour.Status previousStatus, TrackableBehaviour.Status newStatus)
    {
        if (newStatus == TrackableBehaviour.Status.DETECTED ||
            newStatus == TrackableBehaviour.Status.TRACKED ||
            newStatus == TrackableBehaviour.Status.EXTENDED_TRACKED)
        {
            // 摄像头扫到图片了！通电，全体出现！
            if (myARModels != null) myARModels.SetActive(true);
        }
        else
        {
            // 图片移开了！断电，全体消失！
            if (myARModels != null) myARModels.SetActive(false);
        }
    }
}