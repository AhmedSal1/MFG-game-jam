using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Boss : Enemy
{
    [Header("Boss - General")]
    [Tooltip("Child holding the boss mesh. It rotates around its parent position")]
    [SerializeField] private Transform visual;
    [Tooltip("Resting local Y of the visual, relative to its parent")]
    [SerializeField] private float visualHeight = 1f;
    [Tooltip("Seconds between the end of an attack and the start of the next one")]
    [SerializeField] private float attackInterval = 3f;
    [Tooltip("Empty space the boss keeps between itself and the player")]
    [SerializeField] private float keepDistance = 1.5f;

    [Header("Audio Clip")]
    public AudioClip SlamHitAudio;
    public AudioClip LaserBeamAttackAudio;
    public AudioClip HitAudio;

    [Header("Shake (attack warning)")]
    [SerializeField] private float shakeDuration = 0.6f;
    [SerializeField] private float shakeIntensity = 0.1f;

    [Header("Laser Beam")]
    [SerializeField] private LineRenderer laserLine;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float laserRange = 20f;
    [SerializeField] private int laserDamage = 15;
    [Tooltip("Time between aim lock and shot: this is the dodge window")]
    [SerializeField] private float laserAimTime = 0.5f;
    [SerializeField] private float laserDuration = 0.3f;
    [SerializeField] private float aimWidth = 0.05f;
    [SerializeField] private float beamWidth = 0.6f;
    [SerializeField] private float playerRadius = 0.5f;
    [Tooltip("Walls that block the laser. Do NOT include the player or boss layers")]
    [SerializeField] private LayerMask obstacleMask;

    [Header("Ground Slam")]
    [Tooltip("BoxCollider on a child of the boss: it defines the hit area and scales with the boss")]
    [SerializeField] private BoxCollider slamArea;
    [Tooltip("Optional: LineRenderer that draws the area outline during the attack")]
    [SerializeField] private LineRenderer slamOutline;
    [SerializeField] private float outlineWidth = 0.15f;
    [SerializeField] private int slamDamage = 25;
    [SerializeField] private float slamAngle = 90f;
    [Tooltip("Lowest local Y the visual can reach during the slam, so it doesn't sink into the ground")]
    [SerializeField] private float slamMinHeight = 0.5f;
    [SerializeField] private float slamDownTime = 0.2f;
    [SerializeField] private float slamHoldTime = 0.4f;
    [SerializeField] private float slamRecoverTime = 0.6f;

    private bool isAttacking;
    private float nextAttackTime;
    private Vector3 visualStartPos;
    private Quaternion visualStartRot;
    private Collider playerCollider;
    private PlayerHealth playerHealth;
    [SerializeField] Image healthBar;
    [SerializeField] TextMeshProUGUI healthText;

    protected override void Awake()
    {
        base.Awake();

        visualStartPos = visual.localPosition;
        visualStartPos.y = visualHeight;
        visualStartRot = visual.localRotation;

        laserLine.useWorldSpace = true;
        laserLine.positionCount = 2;

        // the box is only used for its size, so it must not collide with anything
        slamArea.enabled = false;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        ResetAttackState();
        nextAttackTime = Time.time + attackInterval;
        UpdateHealthUI();
    }

    private void OnDisable()
    {
        // coroutines stop on their own, here we reset the visuals
        ResetAttackState();
    }

    private void ResetAttackState()
    {
        isAttacking = false;
        laserLine.enabled = false;
        visual.localPosition = visualStartPos;
        visual.localRotation = visualStartRot;

        HideSlamOutline();
    }

    public override void TakeDamage(int damage)
    {
        if (isDead) return;

        PlaySound(HitAudio);
        base.TakeDamage(damage);
        UpdateHealthUI();
    }

    public override void ApplyDifficulty(float difficulty, float multiplier)
    {
        base.ApplyDifficulty(difficulty, multiplier);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        int shown = Mathf.Max(currentHealth, 0);
        healthBar.DOKill(); // stop the previous tween
        healthBar.DOFillAmount((float)shown / maxHealth, 0.5f);
        healthText.text = shown + " / " + maxHealth;
    }

    // the boss is immune to knockback
    public override void KnockBack(float force, Vector3 dir) { }

    protected override void Move()
    {
        if (isAttacking)
        {
            // stand still, but keep gravity active
            controller.SimpleMove(Vector3.zero);
            if (agent.isOnNavMesh)
                agent.nextPosition = transform.position;
            return;
        }

        if (!freezed && Time.time >= nextAttackTime && TryAttack())
            return;

        if (IsCloseToPlayer())
            MoveController(Vector3.zero); // stop, but keep facing the player
        else
            base.Move();
    }

    private bool IsCloseToPlayer()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        // the boss radius follows its scale, so bigger bosses stop further away
        float bossRadius = controller.radius * transform.lossyScale.x;
        return toPlayer.magnitude <= bossRadius + playerRadius + keepDistance;
    }

    private bool TryAttack()
    {
        // don't attack if the player is too far away
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.magnitude > laserRange) return false;

        // random pick between the two attacks (50/50)
        Vector3 farEdge = slamArea.transform.TransformPoint(slamArea.center + Vector3.forward * slamArea.size.z * 0.5f);
        Vector3 reach = farEdge - transform.position;
        reach.y = 0f;

        bool useLaser = toPlayer.magnitude > reach.magnitude || Random.value < 0.5f;
        Debug.Log($"{name} attack: {(useLaser ? "Laser Beam" : "Ground Slam")}");

        IEnumerator attack = useLaser ? LaserBeam() : GroundSlam();
        StartCoroutine(Attack(attack));
        return true;
    }

    private IEnumerator Attack(IEnumerator attack)
    {
        isAttacking = true;
        yield return attack;
        isAttacking = false;
        nextAttackTime = Time.time + attackInterval;
    }

    // ---------------- LASER BEAM ----------------

    private IEnumerator LaserBeam()
    {
        yield return Shake();

        // the position is saved NOW and no longer follows the player
        Vector3 aimDirection = (GetPlayerCenter() - firePoint.position).normalized;
        Vector3 target = firePoint.position + aimDirection * laserRange;
        Vector3 flatDirection = target - transform.position;
        flatDirection.y = 0f;

        // thin aiming line
        SetLaserWidth(aimWidth);
        laserLine.enabled = true;

        for (float t = 0f; t < laserAimTime; t += AttackDeltaTime())
        {
            if (!freezed)
                RotateTowards(flatDirection);
            UpdateLaser(target);
            yield return null;
        }

        // fire
        SetLaserWidth(beamWidth);
        PlaySound(LaserBeamAttackAudio);
        bool hasHit = false;

        for (float t = 0f; t < laserDuration; t += AttackDeltaTime())
        {
            Vector3 end = UpdateLaser(target);

            if (!hasHit && !freezed && IsPlayerOnBeam(firePoint.position, end))
            {
                hasHit = true;
                DamagePlayer(laserDamage);
            }
            yield return null;
        }

        laserLine.enabled = false;
    }

    private Vector3 UpdateLaser(Vector3 target)
    {
        Vector3 start = firePoint.position;
        Vector3 end = target;

        if (Physics.Linecast(start, target, out RaycastHit hit, obstacleMask, QueryTriggerInteraction.Ignore))
            end = hit.point;

        laserLine.SetPosition(0, start);
        laserLine.SetPosition(1, end);
        return end;
    }

    private void SetLaserWidth(float width)
    {
        laserLine.startWidth = width;
        laserLine.endWidth = width;
    }

    private bool IsPlayerOnBeam(Vector3 start, Vector3 end)
    {
        Vector3 point = GetPlayerCenter();
        Vector3 segment = end - start;
        float along = Mathf.Clamp01(Vector3.Dot(point - start, segment) / Mathf.Max(segment.sqrMagnitude, 0.0001f));
        Vector3 closest = start + segment * along;

        return Vector3.Distance(point, closest) <= beamWidth * 0.5f + playerRadius;
    }

    // ---------------- GROUND SLAM ----------------

    private IEnumerator GroundSlam()
    {
        ShowSlamOutline();

        yield return Shake();

        // headbutt towards the ground (accelerating)
        for (float t = 0f; t < slamDownTime; t += AttackDeltaTime())
        {
            float k = t / slamDownTime;
            SetVisualAngle(slamAngle * k * k);
            yield return null;
        }
        SetVisualAngle(slamAngle);

        // impact: the hit check happens only at this moment
        PlaySound(SlamHitAudio);
        if (IsPlayerInSlamArea())
            DamagePlayer(slamDamage);

        HideSlamOutline();

        yield return Wait(slamHoldTime);

        // return to the starting position
        for (float t = 0f; t < slamRecoverTime; t += AttackDeltaTime())
        {
            SetVisualAngle(Mathf.SmoothStep(slamAngle, 0f, t / slamRecoverTime));
            yield return null;
        }
        SetVisualAngle(0f);
    }

    // rotates the visual on the X axis, pivoting around the parent position
    private void SetVisualAngle(float angle)
    {
        Quaternion rotation = Quaternion.Euler(angle, 0f, 0f);
        Vector3 position = rotation * visualStartPos;
        position.y = Mathf.Max(position.y, Mathf.Min(slamMinHeight, visualHeight));
        visual.localPosition = position;
        visual.localRotation = rotation * visualStartRot;
    }

    private void ShowSlamOutline()
    {
        if (slamOutline == null) return;

        // the four corners of the bottom face of the box
        Vector3 half = slamArea.size * 0.5f;
        Vector3[] corners =
        {
            new Vector3(-half.x, -half.y, -half.z),
            new Vector3(-half.x, -half.y,  half.z),
            new Vector3( half.x, -half.y,  half.z),
            new Vector3( half.x, -half.y, -half.z)
        };

        slamOutline.useWorldSpace = true;
        slamOutline.loop = true;
        slamOutline.startWidth = outlineWidth;
        slamOutline.endWidth = outlineWidth;
        slamOutline.positionCount = corners.Length;

        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 point = slamArea.transform.TransformPoint(slamArea.center + corners[i]);
            slamOutline.SetPosition(i, point + Vector3.up * 0.05f);
        }

        slamOutline.enabled = true;
    }

    private void HideSlamOutline()
    {
        if (slamOutline != null)
            slamOutline.enabled = false;
    }

    private bool IsPlayerInSlamArea()
    {
        // player position in the local space of the box
        Vector3 local = slamArea.transform.InverseTransformPoint(GetPlayerCenter()) - slamArea.center;
        Vector3 half = slamArea.size * 0.5f;

        return Mathf.Abs(local.x) <= half.x &&
               Mathf.Abs(local.y) <= half.y &&
               Mathf.Abs(local.z) <= half.z;
    }

    // ---------------- UTILITY ----------------

    private IEnumerator Shake()
    {
        for (float t = 0f; t < shakeDuration; t += AttackDeltaTime())
        {
            if (!freezed)
                visual.localPosition = visualStartPos + Random.insideUnitSphere * shakeIntensity;
            yield return null;
        }
        visual.localPosition = visualStartPos;
    }

    protected override void Die(bool killedByPlayer = true)
    {
        if(isDead) return;

        MusicFader.instance.changeMusic(MusicFader.instance.gameMusic);
        ScreenFader.instance.loadLevel(1,3);
        base.Die(killedByPlayer);
    }

    private IEnumerator Wait(float duration)
    {
        for (float t = 0f; t < duration; t += AttackDeltaTime())
            yield return null;
    }

    // if the boss is frozen the attack pauses too
    private float AttackDeltaTime()
    {
        return freezed ? 0f : Time.deltaTime;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
            SoundFXManger.Instance.PlaySoundFXClip(clip, transform.position, 1, true);
    }

    private Vector3 GetPlayerCenter()
    {
        if (playerCollider == null)
            playerCollider = playerObj.GetComponentInChildren<Collider>();

        return playerCollider != null ? playerCollider.bounds.center : player.position;
    }

    private void DamagePlayer(int baseDamage)
    {
        int damage = Mathf.RoundToInt(baseDamage + damageMultipliers);

        if (playerHealth == null)
            playerHealth = playerObj.GetComponentInChildren<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.takeDamage(damage);
        else
            Debug.LogError($"{name}: no PlayerHealth found on the player");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, laserRange);

        if (slamArea != null)
        {
            Gizmos.color = Color.red;
            Gizmos.matrix = slamArea.transform.localToWorldMatrix;
            Gizmos.DrawWireCube(slamArea.center, slamArea.size);
        }
    }
}