using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("이동 및 점프 설정")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 12f;

    [Header("체크포인트 및 리스폰 설정")]
    [SerializeField] private Transform checkpoint;
    [SerializeField] private float respawnDelay = 0.5f;

    [Header("Ghost 오브젝트 설정")]
    [SerializeField] private float ghostDisableDuration = 3f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;

    private float moveInput;
    private int groundContactCount;
    private bool isDead;
    private readonly HashSet<GameObject> activeGhosts = new HashSet<GameObject>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (isDead || Keyboard.current == null) return;

        moveInput = 0f;
        if (Keyboard.current.aKey.isPressed) moveInput -= 1f;
        if (Keyboard.current.dKey.isPressed) moveInput += 1f;

        if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
            && groundContactCount > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    groundContactCount++;
                    break;
                }
            }
        }
        else if (collision.gameObject.CompareTag("KillPart"))
        {
            DieAndRespawn();
        }
        else if (collision.gameObject.CompareTag("ghost"))
        {
            TriggerGhost(collision.gameObject);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            groundContactCount = Mathf.Max(0, groundContactCount - 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("KillPart"))
        {
            DieAndRespawn();
        }
        else if (other.CompareTag("ghost"))
        {
            TriggerGhost(other.gameObject);
        }
    }

    private void TriggerGhost(GameObject ghostObj)
    {
        if (activeGhosts.Contains(ghostObj)) return;
        StartCoroutine(GhostRoutine(ghostObj));
    }

    private IEnumerator GhostRoutine(GameObject ghostObj)
    {
        activeGhosts.Add(ghostObj);

        Collider2D[] colliders = ghostObj.GetComponentsInChildren<Collider2D>();
        SpriteRenderer[] renderers = ghostObj.GetComponentsInChildren<SpriteRenderer>();

        foreach (Collider2D col in colliders) col.enabled = false;
        foreach (SpriteRenderer sr in renderers) sr.enabled = false;

        yield return new WaitForSeconds(ghostDisableDuration);

        if (ghostObj != null)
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

        activeGhosts.Remove(ghostObj);
    }

    private void DieAndRespawn()
    {
        if (isDead) return;
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isDead = true;

        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (boxCollider != null) boxCollider.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        if (checkpoint != null)
        {
            transform.position = checkpoint.position;
        }

        groundContactCount = 0;
        rb.simulated = true;
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (boxCollider != null) boxCollider.enabled = true;

        isDead = false;
    }
}
