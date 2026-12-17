using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CoinItem : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player != null)
            {
                player.ActivateCoinMagnet();
            }

            // CoinItem 오브젝트 삭제
            Destroy(gameObject);
        }
    }
}
