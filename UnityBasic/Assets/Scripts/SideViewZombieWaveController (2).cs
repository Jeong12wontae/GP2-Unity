using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class SideViewZombieWaveController : MonoBehaviour
{
    [Header("VFX Prefabs (From Assets/Prefabs/VFX)")]
    public GameObject hitImpactPrefab;
    public GameObject enemyDestructionPrefab;
    public GameObject slashProjectilePrefab;
    public GameObject linearBeamPrefab;
    public GameObject circularAuraPrefab;

    [Header("Player Settings")]
    public float moveSpeed = 6.5f;
    public float jumpForce = 11.5f;
    public float projectileSpeed = 18f;
    public int playerMaxHp = 100;

    [Header("Zombie Wave Settings")]
    public int baseZombiesPerWave = 3;
    public int additionalZombiesPerWave = 2;
    public float spawnInterval = 0.65f;

    [Header("Game Juice Settings")]
    public float baseCameraShakeDecay = 18f;
    public float hitstopTimeScale = 0.05f;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction meleeAttackAction;
    private InputAction projectileSkillAction;
    private InputAction beamSkillAction;
    private InputAction auraSkillAction;

    private Transform playerTf;
    private Rigidbody2D playerRb;
    private SpriteRenderer playerSr;
    private Vector3 playerBaseScale = new Vector3(0.9f, 1.6f, 1f);
    private Vector3 playerCurrentScale = new Vector3(0.9f, 1.6f, 1f);
    private int playerHp;
    private float facingDir = 1f;
    private bool isGrounded = true;
    private bool wasGrounded = true;

    private int currentWave = 0;
    private int zombiesRemainingToSpawn = 0;
    private float spawnTimer = 0f;
    private bool isWaveSpawning = false;

    private TextMeshProUGUI waveTmpText;
    private float waveTextPulseTimer = 0f;

    private Camera mainCam;
    private Vector3 camOriginPos;
    private float shakeIntensity = 0f;
    private float hitstopTimer = 0f;

    private Material cachedLitMat;
    private Sprite runtimeSquareSprite;

    private readonly List<ZombieEntity> activeZombies = new List<ZombieEntity>();
    private readonly List<ActiveProjectile> projectiles = new List<ActiveProjectile>();
    private readonly List<ActiveLineEffect> lineEffects = new List<ActiveLineEffect>();

    private class ZombieEntity
    {
        public GameObject obj;
        public Transform tf;
        public SpriteRenderer sr;
        public Vector3 baseScale;
        public Vector3 currentScale;
        public float knockbackVelX;
        public int hp;
        public float speed;
        public float attackCooldown;
        public float walkBobPhase;
    }

    private class ActiveProjectile
    {
        public GameObject obj;
        public float dir;
        public float life;
        public int damage;
    }

    private class ActiveLineEffect
    {
        public GameObject obj;
        public LineRenderer lr;
        public float elapsed;
        public float duration;
        public bool isCircular;
        public float maxRadius;
    }

    private void Awake()
    {
        CreateFallbackSprite();
        cachedLitMat = GetSpriteLitMaterial();
        SetupCameraReference();
        SetupEmbeddedInputActions();
        BuildSideViewArena();
        BuildWaveOnlyTmpUI();
        StartNextWave();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        meleeAttackAction.Enable();
        projectileSkillAction.Enable();
        beamSkillAction.Enable();
        auraSkillAction.Enable();
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        moveAction.Disable();
        jumpAction.Disable();
        meleeAttackAction.Disable();
        projectileSkillAction.Disable();
        beamSkillAction.Disable();
        auraSkillAction.Disable();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        moveAction.Dispose();
        jumpAction.Dispose();
        meleeAttackAction.Dispose();
        projectileSkillAction.Dispose();
        beamSkillAction.Dispose();
        auraSkillAction.Dispose();
    }

    private void SetupCameraReference()
    {
        mainCam = Camera.main;
        if (mainCam != null)
        {
            camOriginPos = mainCam.transform.position;
        }
    }

    private void CreateFallbackSprite()
    {
        Texture2D tex = new Texture2D(16, 16);
        Color[] cols = new Color[16 * 16];
        for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();
        runtimeSquareSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
    }

    private Material GetSpriteLitMaterial()
    {
        Shader litShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
        if (litShader != null) return new Material(litShader);
        return new Material(Shader.Find("Sprites/Default"));
    }

    private void SetupEmbeddedInputActions()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        jumpAction.AddBinding("<Keyboard>/w");
        jumpAction.AddBinding("<Keyboard>/upArrow");

        meleeAttackAction = new InputAction("MeleeAttack", InputActionType.Button, "<Keyboard>/j");
        meleeAttackAction.AddBinding("<Mouse>/leftButton");

        projectileSkillAction = new InputAction("ProjectileSkill", InputActionType.Button, "<Keyboard>/k");
        projectileSkillAction.AddBinding("<Mouse>/rightButton");

        beamSkillAction = new InputAction("BeamSkill", InputActionType.Button, "<Keyboard>/l");
        auraSkillAction = new InputAction("AuraSkill", InputActionType.Button, "<Keyboard>/u");

        jumpAction.performed += ctx => TryJump();
        meleeAttackAction.performed += ctx => UseMeleeSlash();
        projectileSkillAction.performed += ctx => UseProjectileSkill();
        beamSkillAction.performed += ctx => UseLinearBeamSkill();
        auraSkillAction.performed += ctx => UseCircularAuraSkill();
    }

    private void BuildSideViewArena()
    {
        // Ground
        GameObject ground = new GameObject("ArenaGround");
        ground.transform.position = new Vector3(0f, -3.5f, 0f);
        ground.transform.localScale = new Vector3(32f, 1f, 1f);
        SpriteRenderer gSr = ground.AddComponent<SpriteRenderer>();
        gSr.sprite = runtimeSquareSprite;
        gSr.material = cachedLitMat;
        gSr.color = new Color(0.18f, 0.2f, 0.24f);
        ground.AddComponent<BoxCollider2D>();

        // Player
        playerHp = playerMaxHp;
        GameObject pObj = new GameObject("Player_SideView");
        pObj.transform.position = new Vector3(0f, -2.2f, 0f);
        pObj.transform.localScale = playerBaseScale;
        playerTf = pObj.transform;
        playerSr = pObj.AddComponent<SpriteRenderer>();
        playerSr.sprite = runtimeSquareSprite;
        playerSr.material = cachedLitMat;
        playerSr.color = new Color(0.25f, 0.78f, 1f);
        playerSr.sortingOrder = 10;

        playerRb = pObj.AddComponent<Rigidbody2D>();
        playerRb.constraints = RigidbodyConstraints2D.FreezeRotation;
        playerRb.gravityScale = 2.6f;
        pObj.AddComponent<BoxCollider2D>();
    }

    // UI: Only TextMeshProUGUI displaying Wave number using RectTransform Anchors
    private void BuildWaveOnlyTmpUI()
    {
        GameObject canvasObj = new GameObject("WaveUICanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject textObj = new GameObject("WaveCountTMP");
        textObj.transform.SetParent(canvasObj.transform, false);

        waveTmpText = textObj.AddComponent<TextMeshProUGUI>();
        waveTmpText.alignment = TextAlignmentOptions.Center;
        waveTmpText.fontSize = 56f;
        waveTmpText.fontStyle = FontStyles.Bold;
        waveTmpText.color = Color.white;
        waveTmpText.text = "WAVE 1";

        RectTransform rect = waveTmpText.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -45f);
        rect.sizeDelta = new Vector2(500f, 90f);
    }

    private void StartNextWave()
    {
        currentWave++;
        if (waveTmpText != null)
        {
            waveTmpText.text = $"WAVE {currentWave}";
            waveTextPulseTimer = 0.45f;
        }

        // Wave start visual feedback using existing CircularAura prefab
        if (playerTf != null && circularAuraPrefab != null)
        {
            GameObject waveAura = Instantiate(circularAuraPrefab, playerTf.position, Quaternion.identity);
            LineRenderer lr = waveAura.GetComponent<LineRenderer>();
            if (lr != null)
            {
                lr.useWorldSpace = false;
                lr.loop = true;
                lineEffects.Add(new ActiveLineEffect
                {
                    obj = waveAura,
                    lr = lr,
                    elapsed = 0f,
                    duration = 0.45f,
                    isCircular = true,
                    maxRadius = 5.0f
                });
            }
        }

        TriggerCameraShake(0.18f);

        zombiesRemainingToSpawn = baseZombiesPerWave + (currentWave - 1) * additionalZombiesPerWave;
        spawnTimer = 0f;
        isWaveSpawning = true;
    }

    private void Update()
    {
        float unscaledDt = Time.unscaledDeltaTime;
        UpdateHitstop(unscaledDt);
        UpdateCameraShake(unscaledDt);
        UpdateWaveTextJuice(unscaledDt);

        float dt = Time.deltaTime;
        UpdateWaveLoop(dt);
        UpdatePlayerMovement(dt);
        UpdateZombiesLoop(dt);
        UpdateProjectiles(dt);
        UpdateLineEffects(dt);
    }

    // --- Game Juice Helpers ---
    private void TriggerHitstop(float duration)
    {
        if (duration > hitstopTimer)
        {
            hitstopTimer = duration;
            Time.timeScale = hitstopTimeScale;
        }
    }

    private void UpdateHitstop(float unscaledDt)
    {
        if (hitstopTimer > 0f)
        {
            hitstopTimer -= unscaledDt;
            if (hitstopTimer <= 0f)
            {
                hitstopTimer = 0f;
                Time.timeScale = 1f;
            }
        }
    }

    private void TriggerCameraShake(float intensity)
    {
        shakeIntensity = Mathf.Max(shakeIntensity, intensity);
    }

    private void UpdateCameraShake(float unscaledDt)
    {
        if (mainCam == null) return;

        if (shakeIntensity > 0.001f)
        {
            Vector2 offset = Random.insideUnitCircle * shakeIntensity;
            mainCam.transform.position = camOriginPos + new Vector3(offset.x, offset.y, 0f);
            shakeIntensity = Mathf.Lerp(shakeIntensity, 0f, baseCameraShakeDecay * unscaledDt);
        }
        else
        {
            shakeIntensity = 0f;
            mainCam.transform.position = camOriginPos;
        }
    }

    private void UpdateWaveTextJuice(float unscaledDt)
    {
        if (waveTmpText == null) return;

        if (waveTextPulseTimer > 0f)
        {
            waveTextPulseTimer -= unscaledDt;
            float norm = Mathf.Clamp01(waveTextPulseTimer / 0.45f);
            float scale = 1f + Mathf.Sin(norm * Mathf.PI) * 0.42f;
            waveTmpText.rectTransform.localScale = new Vector3(scale, scale, 1f);
            waveTmpText.color = Color.Lerp(Color.white, new Color(1f, 0.85f, 0.25f), norm);
        }
        else
        {
            waveTmpText.rectTransform.localScale = Vector3.one;
            waveTmpText.color = Color.white;
        }
    }

    private void ApplyPlayerSquash(float xMult, float yMult)
    {
        playerCurrentScale = new Vector3(playerBaseScale.x * xMult, playerBaseScale.y * yMult, 1f);
    }

    private void UpdateWaveLoop(float dt)
    {
        if (isWaveSpawning)
        {
            spawnTimer -= dt;
            if (spawnTimer <= 0f && zombiesRemainingToSpawn > 0)
            {
                SpawnZombie();
                zombiesRemainingToSpawn--;
                spawnTimer = spawnInterval;

                if (zombiesRemainingToSpawn <= 0)
                {
                    isWaveSpawning = false;
                }
            }
        }
        else if (activeZombies.Count == 0)
        {
            StartNextWave();
        }
    }

    private void SpawnZombie()
    {
        float side = Random.value < 0.5f ? -1f : 1f;
        Vector3 spawnPos = new Vector3(side * Random.Range(10.5f, 13.5f), -2.2f, 0f);

        GameObject zObj = new GameObject($"Zombie_W{currentWave}");
        zObj.transform.position = spawnPos;
        Vector3 zBaseScale = new Vector3(0.95f, 1.6f, 1f);
        zObj.transform.localScale = new Vector3(zBaseScale.x * 1.3f, zBaseScale.y * 0.6f, 1f);

        SpriteRenderer zSr = zObj.AddComponent<SpriteRenderer>();
        zSr.sprite = runtimeSquareSprite;
        zSr.material = cachedLitMat;
        zSr.color = new Color(0.35f, 0.85f, 0.35f);
        zSr.sortingOrder = 9;

        int scaledHp = 25 + (currentWave - 1) * 5;
        float scaledSpeed = Mathf.Min(5.2f, 2.1f + (currentWave - 1) * 0.18f + Random.Range(-0.2f, 0.3f));

        activeZombies.Add(new ZombieEntity
        {
            obj = zObj,
            tf = zObj.transform,
            sr = zSr,
            baseScale = zBaseScale,
            currentScale = zObj.transform.localScale,
            knockbackVelX = 0f,
            hp = scaledHp,
            speed = scaledSpeed,
            attackCooldown = 0f,
            walkBobPhase = Random.Range(0f, Mathf.PI * 2f)
        });
    }

    private void UpdatePlayerMovement(float dt)
    {
        if (playerTf == null) return;

        float moveInput = moveAction.ReadValue<float>();
        if (Mathf.Abs(moveInput) > 0.01f)
        {
            facingDir = Mathf.Sign(moveInput);
        }

        Vector2 vel = playerRb.linearVelocity;
        vel.x = moveInput * moveSpeed;
        playerRb.linearVelocity = vel;

        wasGrounded = isGrounded;
        if (playerTf.position.y <= -2.18f && Mathf.Abs(playerRb.linearVelocity.y) < 0.05f)
        {
            isGrounded = true;
            if (!wasGrounded)
            {
                // Landing squash & dust impact VFX
                ApplyPlayerSquash(1.32f, 0.72f);
                SpawnOneShotVFX(hitImpactPrefab, playerTf.position + new Vector3(0f, -0.75f, 0f));
            }
        }

        // Smoothly recover Squash & Stretch back to base scale + subtle run tilt
        playerCurrentScale = Vector3.Lerp(playerCurrentScale, playerBaseScale, 16f * dt);
        playerTf.localScale = playerCurrentScale;

        float targetTilt = -moveInput * 7f;
        float currentZ = Mathf.LerpAngle(playerTf.eulerAngles.z, targetTilt, 15f * dt);
        playerTf.rotation = Quaternion.Euler(0f, 0f, currentZ);
    }

    private void TryJump()
    {
        if (playerRb != null && isGrounded)
        {
            isGrounded = false;
            Vector2 vel = playerRb.linearVelocity;
            vel.y = jumpForce;
            playerRb.linearVelocity = vel;

            // Jump vertical stretch
            ApplyPlayerSquash(0.74f, 1.32f);
            SpawnOneShotVFX(hitImpactPrefab, playerTf.position + new Vector3(0f, -0.75f, 0f));
        }
    }

    // Skill 1 (J / LMB): Melee Slash + Lunge + Hitstop + Shake
    private void UseMeleeSlash()
    {
        if (playerTf == null) return;

        // Forward dash lunge & horizontal stretch
        playerTf.position += new Vector3(facingDir * 0.45f, 0f, 0f);
        ApplyPlayerSquash(1.35f, 0.78f);

        Vector3 slashCenter = playerTf.position + new Vector3(facingDir * 1.45f, 0f, 0f);
        SpawnOneShotVFX(hitImpactPrefab, slashCenter);

        bool hitAny = false;
        for (int i = activeZombies.Count - 1; i >= 0; i--)
        {
            ZombieEntity z = activeZombies[i];
            if (z.tf != null && Vector2.Distance(slashCenter, z.tf.position) <= 2.0f)
            {
                DamageZombie(i, 20, z.tf.position, facingDir * 11f);
                hitAny = true;
            }
        }

        if (hitAny)
        {
            TriggerHitstop(0.045f);
            TriggerCameraShake(0.24f);
        }
        else
        {
            TriggerCameraShake(0.06f);
        }
    }

    // Skill 2 (K / RMB): Projectile + Recoil
    private void UseProjectileSkill()
    {
        if (playerTf == null || slashProjectilePrefab == null) return;

        // Recoil kickback & squash
        playerTf.position -= new Vector3(facingDir * 0.2f, 0f, 0f);
        ApplyPlayerSquash(0.8f, 1.22f);
        TriggerCameraShake(0.1f);

        Vector3 spawnPos = playerTf.position + new Vector3(facingDir * 0.95f, 0.1f, 0f);
        GameObject projObj = Instantiate(slashProjectilePrefab, spawnPos, Quaternion.identity);
        projectiles.Add(new ActiveProjectile
        {
            obj = projObj,
            dir = facingDir,
            life = 2.2f,
            damage = 25
        });
    }

    // Skill 3 (L): Linear Piercing Beam + Heavy Recoil & Screen Shake
    private void UseLinearBeamSkill()
    {
        if (playerTf == null || linearBeamPrefab == null) return;

        playerTf.position -= new Vector3(facingDir * 0.35f, 0f, 0f);
        ApplyPlayerSquash(1.4f, 0.72f);
        TriggerCameraShake(0.32f);

        Vector3 startPos = playerTf.position + new Vector3(facingDir * 0.7f, 0.1f, 0f);
        Vector3 endPos = startPos + new Vector3(facingDir * 10.5f, 0f, 0f);

        GameObject beamObj = Instantiate(linearBeamPrefab, Vector3.zero, Quaternion.identity);
        LineRenderer lr = beamObj.GetComponent<LineRenderer>();
        if (lr != null)
        {
            lr.useWorldSpace = true;
            lr.positionCount = 3;
            lr.SetPosition(0, startPos);
            lr.SetPosition(1, (startPos + endPos) * 0.5f);
            lr.SetPosition(2, endPos);

            lineEffects.Add(new ActiveLineEffect
            {
                obj = beamObj,
                lr = lr,
                elapsed = 0f,
                duration = 0.25f,
                isCircular = false,
                maxRadius = 0f
            });
        }

        bool hitAny = false;
        float minX = Mathf.Min(startPos.x, endPos.x);
        float maxX = Mathf.Max(startPos.x, endPos.x);
        for (int i = activeZombies.Count - 1; i >= 0; i--)
        {
            ZombieEntity z = activeZombies[i];
            if (z.tf != null && z.tf.position.x >= minX && z.tf.position.x <= maxX && Mathf.Abs(z.tf.position.y - startPos.y) <= 1.3f)
            {
                DamageZombie(i, 35, z.tf.position, facingDir * 14f);
                hitAny = true;
            }
        }

        if (hitAny)
        {
            TriggerHitstop(0.06f);
        }
    }

    // Skill 4 (U): Circular Shockwave Aura + Radial Knockback & Heavy Shake
    private void UseCircularAuraSkill()
    {
        if (playerTf == null || circularAuraPrefab == null) return;

        ApplyPlayerSquash(1.38f, 0.72f);
        TriggerCameraShake(0.38f);

        GameObject auraObj = Instantiate(circularAuraPrefab, playerTf.position, Quaternion.identity);
        LineRenderer lr = auraObj.GetComponent<LineRenderer>();
        if (lr != null)
        {
            lr.useWorldSpace = false;
            lr.loop = true;
            lineEffects.Add(new ActiveLineEffect
            {
                obj = auraObj,
                lr = lr,
                elapsed = 0f,
                duration = 0.35f,
                isCircular = true,
                maxRadius = 4.2f
            });
        }

        bool hitAny = false;
        for (int i = activeZombies.Count - 1; i >= 0; i--)
        {
            ZombieEntity z = activeZombies[i];
            if (z.tf != null && Vector2.Distance(playerTf.position, z.tf.position) <= 4.2f)
            {
                float pushDir = Mathf.Sign(z.tf.position.x - playerTf.position.x);
                if (Mathf.Approximately(pushDir, 0f)) pushDir = facingDir;
                DamageZombie(i, 40, z.tf.position, pushDir * 18f);
                hitAny = true;
            }
        }

        if (hitAny)
        {
            TriggerHitstop(0.065f);
        }
    }

    private void UpdateZombiesLoop(float dt)
    {
        if (playerTf == null) return;

        for (int i = activeZombies.Count - 1; i >= 0; i--)
        {
            ZombieEntity z = activeZombies[i];
            if (z.tf == null)
            {
                activeZombies.RemoveAt(i);
                continue;
            }

            // Apply knockback velocity decay
            if (Mathf.Abs(z.knockbackVelX) > 0.05f)
            {
                z.tf.position += new Vector3(z.knockbackVelX * dt, 0f, 0f);
                z.knockbackVelX = Mathf.Lerp(z.knockbackVelX, 0f, 12f * dt);
            }

            float dirToPlayer = Mathf.Sign(playerTf.position.x - z.tf.position.x);
            float dist = Mathf.Abs(playerTf.position.x - z.tf.position.x);

            if (dist > 1.15f)
            {
                z.tf.position += new Vector3(dirToPlayer * z.speed * dt, 0f, 0f);

                // Zombie shambling wobble & squash animation
                z.walkBobPhase += dt * z.speed * 4.5f;
                float wobbleAngle = Mathf.Sin(z.walkBobPhase) * 6f;
                z.tf.rotation = Quaternion.Euler(0f, 0f, wobbleAngle);
            }
            else
            {
                z.tf.rotation = Quaternion.identity;
                z.attackCooldown -= dt;
                if (z.attackCooldown <= 0f)
                {
                    z.attackCooldown = 1.1f;
                    z.currentScale = new Vector3(z.baseScale.x * 1.35f, z.baseScale.y * 0.75f, 1f);
                    DamagePlayer(8, dirToPlayer);
                }
            }

            // Recover zombie Squash & Stretch
            z.currentScale = Vector3.Lerp(z.currentScale, z.baseScale, 14f * dt);
            z.tf.localScale = z.currentScale;
        }
    }

    private void UpdateProjectiles(float dt)
    {
        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            ActiveProjectile p = projectiles[i];
            if (p.obj == null)
            {
                projectiles.RemoveAt(i);
                continue;
            }

            p.life -= dt;
            p.obj.transform.position += new Vector3(p.dir * projectileSpeed * dt, 0f, 0f);

            bool hit = false;
            for (int j = activeZombies.Count - 1; j >= 0; j--)
            {
                ZombieEntity z = activeZombies[j];
                if (z.tf != null && Vector2.Distance(p.obj.transform.position, z.tf.position) <= 1.15f)
                {
                    DamageZombie(j, p.damage, p.obj.transform.position, p.dir * 10f);
                    TriggerHitstop(0.035f);
                    TriggerCameraShake(0.18f);
                    hit = true;
                    break;
                }
            }

            if (hit || p.life <= 0f)
            {
                Destroy(p.obj);
                projectiles.RemoveAt(i);
            }
        }
    }

    private void UpdateLineEffects(float dt)
    {
        for (int i = lineEffects.Count - 1; i >= 0; i--)
        {
            ActiveLineEffect fx = lineEffects[i];
            if (fx.obj == null)
            {
                lineEffects.RemoveAt(i);
                continue;
            }

            fx.elapsed += dt;
            float t = Mathf.Clamp01(fx.elapsed / fx.duration);

            if (fx.lr != null)
            {
                fx.lr.widthMultiplier = 1f - t;

                if (fx.isCircular)
                {
                    float currentRadius = Mathf.Lerp(0.4f, fx.maxRadius, t);
                    int segs = fx.lr.positionCount;
                    for (int s = 0; s < segs; s++)
                    {
                        float angle = ((float)s / segs) * Mathf.PI * 2f;
                        fx.lr.SetPosition(s, new Vector3(Mathf.Cos(angle) * currentRadius, Mathf.Sin(angle) * currentRadius, 0f));
                    }
                }
            }

            if (t >= 1f)
            {
                Destroy(fx.obj);
                lineEffects.RemoveAt(i);
            }
        }
    }

    private void DamageZombie(int index, int amount, Vector3 hitPos, float knockbackImpulse)
    {
        ZombieEntity z = activeZombies[index];
        z.hp -= amount;
        z.knockbackVelX = knockbackImpulse;
        z.currentScale = new Vector3(z.baseScale.x * 0.68f, z.baseScale.y * 1.32f, 1f);

        SpawnOneShotVFX(hitImpactPrefab, hitPos);
        StartCoroutine(FlashSpriteRoutine(z.sr, new Color(0.35f, 0.85f, 0.35f)));

        if (z.hp <= 0)
        {
            Vector3 deathPos = z.tf.position;
            SpawnOneShotVFX(enemyDestructionPrefab, deathPos);
            TriggerCameraShake(0.28f);
            TriggerHitstop(0.05f);
            Destroy(z.obj);
            activeZombies.RemoveAt(index);
        }
    }

    private void DamagePlayer(int amount, float hitDir)
    {
        if (playerTf == null) return;

        playerHp -= amount;
        playerTf.position += new Vector3(hitDir * 0.4f, 0f, 0f);
        ApplyPlayerSquash(0.7f, 1.3f);
        TriggerCameraShake(0.26f);
        TriggerHitstop(0.045f);

        SpawnOneShotVFX(hitImpactPrefab, playerTf.position);
        StartCoroutine(FlashSpriteRoutine(playerSr, new Color(0.25f, 0.78f, 1f)));

        if (playerHp <= 0)
        {
            playerHp = playerMaxHp;
            playerTf.position = new Vector3(0f, -2.2f, 0f);
            for (int i = activeZombies.Count - 1; i >= 0; i--)
            {
                if (activeZombies[i].obj != null) Destroy(activeZombies[i].obj);
            }
            activeZombies.Clear();
            currentWave = 0;
            StartNextWave();
        }
    }

    private IEnumerator FlashSpriteRoutine(SpriteRenderer sr, Color originalColor)
    {
        if (sr == null) yield break;
        sr.color = Color.white;
        yield return new WaitForSecondsRealtime(0.07f);
        if (sr != null) sr.color = originalColor;
    }

    private void SpawnOneShotVFX(GameObject prefab, Vector3 position)
    {
        if (prefab == null) return;
        GameObject vfx = Instantiate(prefab, position, Quaternion.identity);
        Destroy(vfx, 2.0f);
    }
}
