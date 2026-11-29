using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Enemy Configuration")]
    [SerializeField] private EnemyData enemyData;

    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Enemy Drops")]
    [SerializeField] private GameObject xpOrbPrefab;
    [SerializeField] private GameObject healthPickupPrefab;

    [Header("VFX")]
    [SerializeField] private GameObject hitVFXPrefab;
    [SerializeField] private float vfxDestroyDelay = 2f;

    [Header("Audio")]
    [SerializeField] private AudioClip attackSound;
    [Range(0f, 1f)][SerializeField] private float attackVolume = 1.0f;




    private float currentHealth;
    private float infiniteModeHealthMultiplier = 1f;
    private float infiniteModeXpMultiplier = 1f;
    private float attackTimer;
    private bool isDead = false;

    //EnemyData values after the current level's difficulty multipliers are applied
    private float scaledMaxHealth;
    private float scaledAttackDamage;
    private int scaledXpReward;

    private Rigidbody rb;

    // NavMesh movement
    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();

        if (enemyData == null)
        {
            Debug.LogError($"{gameObject.name} is missing EnemyData data duhh!");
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
            Debug.LogError($"{gameObject.name} is missing a NavMeshAgent!");
        }

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }
    }

    private void Update()
    {
        if (isDead || enemyData == null || player == null || agent == null)
            return;

        if (enemyData == null || player == null || agent == null)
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
            return;
        }

        if (distanceToPlayer > enemyData.attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            AttackPlayer();
        }
    }

    private void AttackPlayer()
    {
        if (isDead) return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            //sets a trigger to tell the animator to play the attack animation
            GetComponentInChildren<Animator>().SetTrigger("AttackOn");
            DealDamageToPlayer();
            attackTimer = enemyData.attackCooldown;
        }
    }

    private void DealDamageToPlayer()
    {
        if (isDead) return;

        PlayerHealth playerHealth = player != null
            ? player.GetComponentInParent<PlayerHealth>()
            : null;

        if (playerHealth == null && player != null)
        {
            playerHealth = player.GetComponentInChildren<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(scaledAttackDamage);
            AudioSource.PlayClipAtPoint(attackSound, transform.position, attackVolume);
            Debug.Log($"{enemyData.enemyName} attacked player for {scaledAttackDamage} damage.");
        }
        else
        {
            Debug.LogWarning("Melee enemy could not find PlayerHealth!");
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        GetComponent<EnemyHitFlash>().TriggerFlash();
        currentHealth -= damage;

        Debug.Log(
            $"{enemyData.enemyName} took {damage} damage. " +
            $"HP: {currentHealth}/{scaledMaxHealth}"
        );

        SpawnHitVFX(transform.position);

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



        Debug.Log($"{enemyData.enemyName} is ded. DED I TELL YA!");

        //spawns exp orb
        if (xpOrbPrefab != null)
        {
            GameObject orbObject = Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);
            //EXPOrb is on a child of the EXPStuff prefab, not the root, so search the children
            EXPOrb orb = orbObject.GetComponentInChildren<EXPOrb>();
            if (orb != null)
            {
                orb.SetXPValue(scaledXpReward);
            }
        }
        else
        {
            Debug.Log("Me when i hate giving the enemy the exp orb prefab");
        }

        if (healthPickupPrefab != null && Random.value <= enemyData.healthDropChance)
        {
            //offsetting so xp and health arent overlapping
            Vector3 spawnOffset = new Vector3(Random.Range(-0.5f, 0.5f), 0f, Random.Range(-0.5f, 0.5f));
            GameObject healthObj = Instantiate(healthPickupPrefab, transform.position + spawnOffset, Quaternion.identity);

            if (healthObj.TryGetComponent<HealthPickup>(out var healthScript))
            {
                healthScript.SetHealValue(enemyData.healthReward);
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

    private void SpawnHitVFX(Vector3 spawnPosition)
    {
        if (hitVFXPrefab != null)
        {
            GameObject vfxInstance = Instantiate(hitVFXPrefab, spawnPosition, Quaternion.identity);
            Destroy(vfxInstance, vfxDestroyDelay);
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
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        yield return new WaitForSeconds(duration);


        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }

        if (agent != null)
        {
            //makes sure agent is in the correct position, then turns back on navmesh stuff

            agent.enabled = true;

            if (UnityEngine.AI.NavMesh.SamplePosition(transform.position, out var hit, 1.5f, UnityEngine.AI.NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
            else
            {
                agent.Warp(transform.position);
            }

        }
    }


}
