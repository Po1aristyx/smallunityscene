using UnityEngine;

public class DynamicLoader : MonoBehaviour
{
    [Header("把下方的骑士蓝色预制体拖到这里")]
    public GameObject knightPrefab; 

    [Header("大山或者识别图（骑士生成的位置）")]
    public Transform spawnPoint; 

    // 这个方法是留给 UI 按钮点击调用的
    public void SpawnKnight()
    {
        if (knightPrefab != null && spawnPoint != null)
        {
            // 在大山的中心位置，凭空生成一个骑士
            Instantiate(knightPrefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);
        }
    }
}