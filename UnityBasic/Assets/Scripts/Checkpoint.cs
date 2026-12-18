using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("체크포인트 설정")]
    [SerializeField] private float stopDuration = 1f;
    [SerializeField] private bool triggerOnce = true;

    private bool isTriggered = false;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (!col.isTrigger)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && isTriggered) return;

        // 충돌한 오브젝트 또는 그 부모에서 Car 컴포넌트를 찾음
        Car car = other.GetComponentInParent<Car>();
        if (car != null)
        {
            isTriggered = true;
            StartCoroutine(StopCarRoutine(car));
        }
    }

    private IEnumerator StopCarRoutine(Car car)
    {
        // Car 스크립트를 비활성화하여 입력 및 이동 정지 (OnDisable 호출로 인풋 액션 비활성화)
        car.enabled = false;

        yield return new WaitForSeconds(stopDuration);

        // 1초 후 다시 이동 가능하도록 활성화
        if (car != null)
        {
            car.enabled = true;
        }
    }
}
