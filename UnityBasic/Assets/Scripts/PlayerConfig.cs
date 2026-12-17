using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerConfig : MonoBehaviour
{
    [Header("이동 설정")]
    [Tooltip("플레이어의 이동 속도입니다.")]
    public float moveSpeed = 5f;

    [Header("성장(동전 획득) 설정")]
    [Tooltip("동전 1개를 획득할 때마다 증가할 크기 값입니다.")]
    public float scaleIncrement = 0.2f;
    [Tooltip("플레이어가 커질 수 있는 최대 크기 배율입니다.")]
    public float maxScale = 5f;
    [Tooltip("동전 오브젝트에 설정된 태그 이름입니다.")]
    public string coinTag = "Coin";

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private int coinCount = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveY += 1f;
            if (Keyboard.current.sKey.isPressed) moveY -= 1f;
            if (Keyboard.current.dKey.isPressed) moveX += 1f;
            if (Keyboard.current.aKey.isPressed) moveX -= 1f;
        }

        moveInput = new Vector2(moveX, moveY).normalized;

        if (rb == null)
        {
            transform.Translate(moveInput * moveSpeed * Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(coinTag))
        {
            CollectCoin(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(coinTag))
        {
            CollectCoin(collision.gameObject);
        }
    }

    private void CollectCoin(GameObject coin)
    {
        coinCount++;
        Destroy(coin);

        Vector3 newScale = transform.localScale + new Vector3(scaleIncrement, scaleIncrement, 0f);
        newScale.x = Mathf.Min(newScale.x, maxScale);
        newScale.y = Mathf.Min(newScale.y, maxScale);
        transform.localScale = newScale;
    }
}
