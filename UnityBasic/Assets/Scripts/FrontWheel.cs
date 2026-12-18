using UnityEngine;

public class FrontWheel : MonoBehaviour
{
    [Header("바퀴 및 흔들림 설정")]
    [SerializeField] private float wheelRadius = 0.5f;
    [SerializeField] private float bounceFrequency = 37.5f;
    [SerializeField] private float bounceAmplitude = 0.015f;

    private Vector3 initPos;
    private float bounceTimer;

    private void Awake()
    {
        initPos = transform.localPosition;
    }

    public void UpdatePart(float moveInput, float distance)
    {
        if (!Mathf.Approximately(moveInput, 0f))
        {
            float rotationAngle = -(distance / (2f * Mathf.PI * wheelRadius)) * 360f;
            transform.Rotate(0f, 0f, rotationAngle);

            bounceTimer += Time.deltaTime * bounceFrequency;
            float offset = Mathf.Cos(bounceTimer) * bounceAmplitude;
            transform.localPosition = initPos + new Vector3(0f, offset, 0f);
        }
        else
        {
            bounceTimer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, initPos, 10f * Time.deltaTime);
        }
    }
}
