using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    private bool isCollected = false;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    // Is Trigger가 체크된 상태에서의 2D 충돌 처리
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    // Is Trigger가 꺼진 일반 물리 충돌 상태에서도 동작하도록 보조 처리
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isCollected) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        isCollected = true;
        // TODO: 여기에 점수 추가나 코인 획득 사운드 재생 코드를 넣을 수 있습니다.
        Destroy(gameObject);
    }
}
