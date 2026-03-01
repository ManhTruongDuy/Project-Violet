using UnityEngine;

public class SceneSpawnPoint : MonoBehaviour
{
    [Tooltip("ID của điểm spawn này (Ví dụ: 'DoorA', 'FromForest'). Phải khớp với ID khai báo ở cửa bên màn trước.")]
    public string spawnID;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 1f);
    }
}
