using UnityEngine;

public class FinalGoal : MonoBehaviour
{
    [Header("클리어 설정")]
    [SerializeField] private Color clearColor = Color.yellow;
    [SerializeField] private string playerTag = "Player";

    private bool hasTriggered;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            CompleteGoal(collision.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            CompleteGoal(other.gameObject);
        }
    }

    private void CompleteGoal(GameObject playerObj)
    {
        if (hasTriggered) return;
        hasTriggered = true;

        SpriteRenderer sr = playerObj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = clearColor;
        }

        Debug.Log("성공");
    }
}
