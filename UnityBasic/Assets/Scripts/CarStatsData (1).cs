using UnityEngine;

[CreateAssetMenu(fileName = "NewCarStats", menuName = "Racing2D/Car Stats Data")]
public class CarStatsData : ScriptableObject
{
    [Header("기본 정보")]
    public string carName = "Racing Car";
    public Color carColor = Color.white;

    [Header("초기 출발 설정 (Start 시 적용)")]
    public float startingGridOffset = 0f;
    public float initialFuel = 100f;

    [Header("자동차 고유 스탯 (Update 시 사용)")]
    public float acceleration = 8f;
    public float turnSpeed = 180f;
    [Range(0.1f, 1.0f)]
    public float driftAbility = 0.85f;
    public float maxSpeed = 12f;

    [Header("특수 능력 보정")]
    public float straightBoostPerSec = 0f;
    public float driftSpeedRetention = 0f;
    public float fuelRegenPerSec = 0f;
}
