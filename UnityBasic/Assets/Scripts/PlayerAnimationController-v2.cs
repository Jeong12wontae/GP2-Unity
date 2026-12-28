using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Animations;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
#endif

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("애니메이션 클립 지정")]
    [Tooltip("기본 대기 클립")]
    public AnimationClip idleClip;
    [Tooltip("이동(A, D) 클립")]
    public AnimationClip walkClip;
    [Tooltip("공격(Q) 클립")]
    public AnimationClip attackClip;
    [Tooltip("피격 클립")]
    public AnimationClip hitClip;
    [Tooltip("사망 클립")]
    public AnimationClip deathClip;

    [Header("플레이어 설정")]
    public int maxHealth = 100;
    public int currentHealth = 100;
    public float moveSpeed = 5f;

    [Header("총알 발사 설정")]
    [Tooltip("발사할 Bullet 프리팹")]
    public GameObject bulletPrefab;
    [Tooltip("총알이 생성될 기준 위치 (미지정 시 자식 중 'BulletStart' 자동 검색)")]
    public Transform bulletStart;
    [Tooltip("총알 이동 속도")]
    public float bulletSpeed = 12f;

    // 내장 인풋 액션
    private InputAction moveAction;
    private InputAction attackAction;

    // Playables 그래프
    private PlayableGraph playableGraph;
    private AnimationMixerPlayable mixerPlayable;
    private AnimationClipPlayable[] clipPlayables;

    private Animator animator;
    private int currentClipIndex = -1;
    private bool isDead = false;
    private bool isActionLocked = false;

    // 클립 인덱스 상수
    private const int IDLE = 0;
    private const int WALK = 1;
    private const int ATTACK = 2;
    private const int HIT = 3;
    private const int DEATH = 4;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;

        // 인스펙터에서 BulletStart를 직접 연결하지 않았다면 플레이어 자식 오브젝트에서 자동 검색
        if (bulletStart == null)
        {
            bulletStart = transform.Find("BulletStart");
        }

        SetupEmbeddedInputActions();
        SetupPlayableGraph();
    }

    private void SetupEmbeddedInputActions()
    {
        moveAction = new InputAction(name: "Move", type: InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");

        attackAction = new InputAction(name: "Attack", type: InputActionType.Button, binding: "<Keyboard>/q");
        attackAction.performed += OnAttackPerformed;
    }

    private void SetupPlayableGraph()
    {
        playableGraph = PlayableGraph.Create("PlayerAnimationGraph");
        playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

        var playableOutput = AnimationPlayableOutput.Create(playableGraph, "Animation", animator);
        mixerPlayable = AnimationMixerPlayable.Create(playableGraph, 5);
        playableOutput.SetSourcePlayable(mixerPlayable);

        AnimationClip[] clips = { idleClip, walkClip, attackClip, hitClip, deathClip };
        clipPlayables = new AnimationClipPlayable[5];

        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i] != null)
            {
                clipPlayables[i] = AnimationClipPlayable.Create(playableGraph, clips[i]);
                playableGraph.Connect(clipPlayables[i], 0, mixerPlayable, i);
            }
        }

        playableGraph.Play();
        PlayClip(IDLE);
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        attackAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        attackAction?.Disable();
    }

    private void Update()
    {
        if (isDead) return;

        // 단발성 액션(Attack, Hit) 재생 완료 체크
        if (isActionLocked && currentClipIndex >= 0 && clipPlayables[currentClipIndex].IsValid())
        {
            double currentTime = clipPlayables[currentClipIndex].GetTime();
            float clipLength = clipPlayables[currentClipIndex].GetAnimationClip().length;

            if (currentTime >= clipLength)
            {
                isActionLocked = false;
            }
            else
            {
                return;
            }
        }

        // A, D 이동 입력 처리
        float moveInput = moveAction.ReadValue<float>();

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            transform.Translate(Vector3.right * moveInput * moveSpeed * Time.deltaTime);
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(moveInput);
            transform.localScale = scale;

            PlayClip(WALK);
        }
        else
        {
            PlayClip(IDLE);
        }
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (isDead || isActionLocked) return;

        PlayClip(ATTACK, resetTime: true);
        isActionLocked = true;

        FireBullet();
    }

    /// <summary>
    /// BulletStart 위치에서 Bullet 프리팹을 생성하고 X좌표(+) 방향으로 무한히 직진시킵니다.
    /// </summary>
    private void FireBullet()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("[PlayerAnimationController] Bullet 프리팹이 할당되지 않았습니다.");
            return;
        }

        Vector3 spawnPos = bulletStart != null ? bulletStart.position : transform.position;
        Quaternion spawnRot = bulletStart != null ? bulletStart.rotation : Quaternion.identity;

        GameObject bulletInstance = Instantiate(bulletPrefab, spawnPos, spawnRot);

        // 별도의 총알 이동 스크립트가 없어도 X축(+) 방향으로 무한히 나아가도록 컴포넌트 부착
        BulletMover mover = bulletInstance.GetComponent<BulletMover>();
        if (mover == null)
        {
            mover = bulletInstance.AddComponent<BulletMover>();
        }
        mover.speed = bulletSpeed;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            PlayClip(HIT, resetTime: true);
            isActionLocked = true;
        }
    }

    private void Die()
    {
        isDead = true;
        isActionLocked = true;
        PlayClip(DEATH, resetTime: true);
    }

    private void PlayClip(int targetIndex, bool resetTime = false)
    {
        if (!clipPlayables[targetIndex].IsValid()) return;
        if (currentClipIndex == targetIndex && !resetTime) return;

        for (int i = 0; i < 5; i++)
        {
            mixerPlayable.SetInputWeight(i, i == targetIndex ? 1f : 0f);
        }

        if (resetTime)
        {
            clipPlayables[targetIndex].SetTime(0);
        }

        currentClipIndex = targetIndex;
    }

    private void OnDestroy()
    {
        moveAction?.Dispose();
        attackAction?.Dispose();

        if (playableGraph.IsValid())
        {
            playableGraph.Destroy();
        }
    }

#if UNITY_EDITOR
    [ContextMenu("지정된 클립으로 Animator Controller 생성")]
    public void CreateAnimatorControllerAsset()
    {
        string path = EditorUtility.SaveFilePanelInProject(
            "Animator Controller 저장",
            "PlayerAnimatorController",
            "controller",
            "생성할 Animator Controller의 저장 위치를 선택하세요."
        );

        if (string.IsNullOrEmpty(path)) return;

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        controller.AddParameter("IsWalking", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);

        AnimatorState idleState = AddStateIfClipExists(rootStateMachine, "Idle", idleClip, true);
        AnimatorState walkState = AddStateIfClipExists(rootStateMachine, "Walk", walkClip, false);
        AnimatorState attackState = AddStateIfClipExists(rootStateMachine, "Attack", attackClip, false);
        AnimatorState hitState = AddStateIfClipExists(rootStateMachine, "Hit", hitClip, false);
        AnimatorState deathState = AddStateIfClipExists(rootStateMachine, "Death", deathClip, false);

        if (idleState != null && walkState != null)
        {
            var toWalk = idleState.AddTransition(walkState);
            toWalk.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
            toWalk.hasExitTime = false;
            toWalk.duration = 0.05f;

            var toIdle = walkState.AddTransition(idleState);
            toIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");
            toIdle.hasExitTime = false;
            toIdle.duration = 0.05f;
        }

        SetupAnyStateTrigger(rootStateMachine, attackState, idleState, "Attack", true);
        SetupAnyStateTrigger(rootStateMachine, hitState, idleState, "Hit", true);
        SetupAnyStateTrigger(rootStateMachine, deathState, null, "Death", false);

        GetComponent<Animator>().runtimeAnimatorController = controller;
        AssetDatabase.SaveAssets();
        Debug.Log($"[PlayerAnimationController] Animator Controller가 성공적으로 생성되었습니다: {path}");
    }

    private AnimatorState AddStateIfClipExists(AnimatorStateMachine sm, string stateName, AnimationClip clip, bool isDefault)
    {
        AnimatorState state = sm.AddState(stateName);
        state.motion = clip;
        if (isDefault) sm.defaultState = state;
        return state;
    }

    private void SetupAnyStateTrigger(AnimatorStateMachine sm, AnimatorState targetState, AnimatorState returnState, string triggerName, bool returnToIdle)
    {
        if (targetState == null) return;

        var anyTransition = sm.AddAnyStateTransition(targetState);
        anyTransition.AddCondition(AnimatorConditionMode.If, 0, triggerName);
        anyTransition.hasExitTime = false;
        anyTransition.duration = 0.05f;

        if (returnToIdle && returnState != null)
        {
            var exitTransition = targetState.AddTransition(returnState);
            exitTransition.hasExitTime = true;
            exitTransition.exitTime = 0.95f;
            exitTransition.duration = 0.05f;
        }
    }
#endif
}

/// <summary>
/// 생성된 총알을 월드 X축(+) 방향으로 무한히 직진시키는 컴포넌트입니다.
/// </summary>
public class BulletMover : MonoBehaviour
{
    public float speed = 12f;

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime, Space.World);
    }
}
