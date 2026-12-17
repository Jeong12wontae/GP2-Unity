using UnityEngine;

public class CameraConfig : MonoBehaviour
{
    [Header("타겟 설정")]
    [Tooltip("카메라가 따라다닐 플레이어의 Transform을 연결하세요. 비워두면 'Player' 태그를 자동으로 찾습니다.")]
    public Transform player;

    [Header("위치 오프셋 및 옵션")]
    [Tooltip("플레이어 위치로부터의 X, Y 간격(오프셋)을 설정합니다.")]
    public Vector2 offset = Vector2.zero;
    [Tooltip("체크하면 게임 시작 시 현재 카메라와 플레이어의 X, Y 거리 차이를 자동으로 유지합니다.")]
    public bool keepInitialOffset = false;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (player != null && keepInitialOffset)
        {
            offset = new Vector2(
                transform.position.x - player.position.x,
                transform.position.y - player.position.y
            );
        }
    }

    void LateUpdate()
    {
        if (player == null) return;

        transform.position = new Vector3(
            player.position.x + offset.x,
            player.position.y + offset.y,
            transform.position.z
        );
    }
}
