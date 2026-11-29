using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class RangedEnemyController : MonoBehaviour
{
    //same as EnemyController but with some ranged logic.

    [Header("Enemy Configuration")]
    [SerializeField] private EnemyData enemyData;

    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Ranged Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float preferredDistance = 6f;
    [SerializeField] private float retreatDistance = 3f;
    [SerializeField] private float lineOfSightHeight = 1f;
    [SerializeField] private float attackWindUp = 0.5f;
    [SerializeField] private LayerMask obstacleLayers;



    [Header("Enemy Drops")]
    [SerializeField] private GameObject xpOrbPrefab;
    [SerializeField] private GameObject healthPickupPrefab;

    [Header("VFX")]
    [SerializeField] private GameObject hitVFXPrefab;
    [SerializeField] private float vfxDestroyDelay = 2f;

    [Header("Audio")]
    [SerializeField] private AudioClip attackSound;
    [Range(0f, 1f)][SerializeField] private float attackVolume = 1.0f;

    private bool isDead = false;
    private float currentHealth;
    private float infiniteModeHealthMultiplier = 1f;
    private float infiniteModeXpMultiplier = 1f;
    private float attackTimer;
    private float windUpTimer;

    //EnemyData values after the current level's difficulty multipliers are applied
    private float scaledMaxHealth;
    private float scaledAttackDamage;
    private int scaledXpReward;
    private bool preparingAttack;

    private Rigidbody rb;
    private NavMeshAgent agent;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();

        if (enemyData == null)
        {
            Debug.LogError($"{gameObject.name} is missing EnemyData");
            enabled = false;
            return;
        }

        scaledMaxHealth = enemyData.maxHealth * LevelManager.HealthMultiplier * infiniteModeHealthMultiplier;
        scaledAttackDamage = enemyData.attackDamage * LevelManager.DamageMultiplier;
        scaledXpReward = Mathf.RoundToInt(enemyData.xpReward * LevelManager.XpMultiplier * infiniteModeXpMultiplier);

        currentHealth = scaledMaxHealth;

        if (agent != null)
        {
            agent.speed = enemyData.moveSpeed * LevelManager.SpeedMultiplier;
        }
        else
        {
            Debug.LogError($"{gameObject.name} is missing a NavMeshAgent");
            enabled = false;
            return;
        }

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        attackTimer = 0f;
    }

    private void Update()
    {
        if (isDead || player == null || enemyData == null || agent == null)
            return;

        if (player == null || enemyData == null || agent == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distanceToPlayer > enemyData.detectionRange)
        {
            agent.isStopped = true;
            preparingAttack = false;
            return;
        }

        bool canSeePlayer = HasLineOfSight();

        if (!canSeePlayer)
        {
            preparingAttack = false;
            agent.isStopped = false;
            agent.SetDestination(player.position);
            return;
        }

        if (distanceToPlayer < retreatDistance)
        {
            preparingAttack = false;
            agent.isStopped = false;

            Vector3 retreatDirection =
                (transform.position - player.position).normalized;

            Vector3 retreatPosition =
                transform.position + retreatDirection * 3f;

            agent.SetDestination(retreatPosition);
            return;
        }

        if (distanceToPlayer > preferredDistance)
        {
            preparingAttack = false;
            agent.isStopped = false;
            agent.SetDestination(player.position);
            return;
        }

        // make sure player is visible and within range
        agent.isStopped = true;

        Vector3 lookDirection = player.position - transform.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(lookDirection),
                8f * Time.deltaTime
            );
        }

        AttackPlayer();
    }

    private bool HasLineOfSight()
    {
        Vector3 origin = transform.position
            + Vector3.up * lineOfSightHeight;

        Vector3 target = player.position
            + Vector3.up * lineOfSightHeight;

        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        if (Physics.Raycast(
            origin,
            direction.normalized,
            out RaycastHit hit,
            distance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore))
        {
            // this is so walls/obstacles can 'block' the shots
            if (hit.transform != player &&
                !hit.transform.IsChildOf(player))
            {
                return false;
            }
        }

        return true;
    }

    private void AttackPlayer()
    {
        if (isDead) return;

        attackTimer -= Time.deltaTime;

        if (preparingAttack)
        {
            windUpTimer -= Time.deltaTime;

            if (windUpTimer <= 0f)
            {
                FireProjectile();
                preparingAttack = false;
                attackTimer = enemyData.attackCooldown;
            }

            return;
        }

        if (attackTimer <= 0f)
        {
            preparingAttack = true;
            windUpTimer = attackWindUp;

            GetComponentInChildren<Animator>().SetTrigger("AttackOn");
        }
    }

    private void FireProjectile()
    {
        if (isDead) return;

        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogError(
                $"{gameObject.name} is missing its projectile prefab or fire point!"
            );
            return;
        }

        Vector3 direction =
            (player.position - firePoint.position).normalized;

        AudioSource.PlayClipAtPoint(attackSound, transform.position, attackVolume);


        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        // the damage and speed of the projectile is handled in EnemyProjectile script
        EnemyProjectile projectileScript =
            projectile.GetComponent<EnemyProjectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                scaledAttackDamage,
                transform
            );
        }
        else
        {
            Debug.LogError(
                "Projectile prefab is missing EnemyProjectile!"
            );
            Destroy(projectile);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        GetComponent<EnemyHitFlash>().TriggerFlash();
        currentHealth -= damage;

        if (hitVFXPrefab != null)
        {
            GameObject vfx = Instantiate(
                hitVFXPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(vfx, vfxDestroyDelay);
        }

        if (currentHealth <= 0f)
        {
            isDead = true;
            Die();

        }

    }

    private void Die()
    {
        foreach (var col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        GetComponent<EnemyHitFlash>().TriggerFlash();

        if (xpOrbPrefab != null)
        {
            GameObject orbObject = Instantiate(
                xpOrbPrefab,
                transform.position,
                Quaternion.identity
            );

            //EXPOrb is on a child of the EXPStuff prefab, not the root, so search the children
            EXPOrb orb = orbObject.GetComponentInChildren<EXPOrb>();
            if (orb != null)
                orb.SetXPValue(scaledXpReward);
        }

        if (healthPickupPrefab != null &&
            Random.value <= enemyData.healthDropChance)
        {
            Vector3 offset = new Vector3(
                Random.Range(-0.5f, 0.5f),
                0f,
                Random.Range(-0.5f, 0.5f)
            );

            GameObject healthObject = Instantiate(
                healthPickupPrefab,
                transform.position + offset,
                Quaternion.identity
            );

            if (healthObject.TryGetComponent<HealthPickup>(
                out var healthPickup))
            {
                healthPickup.SetHealValue(enemyData.healthReward);
            }
        }

        EnemyHitFlash hitFlash = GetComponent<EnemyHitFlash>();
        if (hitFlash != null)
        {
            hitFlash.TriggerDeathDissolve();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetInfiniteModeHealthMultiplier(float multiplier)
    {
        infiniteModeHealthMultiplier = Mathf.Max(1f, multiplier);
    }

    // Lets the infinite mode spawner raise the XP this enemy drops as you survive longer
    public void SetInfiniteModeXpMultiplier(float multiplier)
    {
        infiniteModeXpMultiplier = Mathf.Max(1f, multiplier);
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return enemyData != null ? scaledMaxHealth : 0f;
    }

    public void ApplyKnockback(Vector3 direction, float force, float duration = 0.2f)
    {
        StartCoroutine(KnockbackRoutine(direction, force, duration));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float force, float duration)
    {
        if (agent != null && agent.enabled) //turns off navmesh stuff temporarily
        {
            agent.enabled = false;
        }

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(direction * force, ForceMode.Impulse);
        }

        yield return new WaitForSeconds(duration);


        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }

        if (agent != null)
        {
            //makes sure agent is in the correct position, then turns back on navmesh stuff
            agent.Warp(transform.position);
            agent.enabled = true;
        }
    }

}

