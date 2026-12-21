using System.Collections;
using UnityEngine;

public class ButtonTriggerObject : MonoBehaviour
{
    [Header("대상 오브젝트 설정")]
    [SerializeField] private GameObject targetObject;
    [SerializeField] private float disableDuration = 3f;

    [Header("플레이어 판별 설정")]
    [SerializeField] private string playerTag = "Player";

    private bool isTriggered;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag))
        {
            ActivateButton();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            ActivateButton();
        }
    }

    private void ActivateButton()
    {
        if (isTriggered || targetObject == null) return;
        StartCoroutine(DisableTargetRoutine());
    }

    private IEnumerator DisableTargetRoutine()
    {
        isTriggered = true;

        Collider2D[] colliders = targetObject.GetComponentsInChildren<Collider2D>();
        SpriteRenderer[] renderers = targetObject.GetComponentsInChildren<SpriteRenderer>();

        foreach (Collider2D col in colliders) col.enabled = false;
        foreach (SpriteRenderer sr in renderers) sr.enabled = false;

        yield return new WaitForSeconds(disableDuration);

        if (targetObject != null)
        {
            foreach (Collider2D col in colliders)
            {
                if (col != null) col.enabled = true;
            }
            foreach (SpriteRenderer sr in renderers)
            {
                if (sr != null) sr.enabled = true;
            }
        }

        isTriggered = false;
    }
}
