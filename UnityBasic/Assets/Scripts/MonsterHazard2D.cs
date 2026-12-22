using UnityEngine;

public class MonsterHazard2D : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("[방해 요소 충돌!] 몬스터에게 잡혔습니다! 플레이어 위치를 초기화합니다.");
            collision.transform.position = Vector3.zero;
        }
    }
}
