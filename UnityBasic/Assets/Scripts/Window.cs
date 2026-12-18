using UnityEngine;

public class Window : MonoBehaviour
{
    [Header("흔들림 설정")]
    [SerializeField] private float bounceFrequency = 25f;
    [SerializeField] private float bounceAmplitude = 0.036f;
    [SerializeField] private float phaseOffset = -0.5f;

    private Vector3 initPos;
    private float bounceTimer;

    private void Awake()
    {
        initPos = transform.localPosition;
    }

    public void UpdatePart(float moveInput)
    {
        if (!Mathf.Approximately(moveInput, 0f))
        {
            bounceTimer += Time.deltaTime * bounceFrequency;
            float offset = Mathf.Sin(bounceTimer + phaseOffset) * bounceAmplitude;
            transform.localPosition = initPos + new Vector3(0f, offset, 0f);
        }
        else
        {
            bounceTimer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, initPos, 10f * Time.deltaTime);
        }
    }
}
