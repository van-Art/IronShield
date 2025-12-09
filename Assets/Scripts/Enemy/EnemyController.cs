using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Patrol,
        Shoot
    }

    [HideInInspector]
    public Animator anim;
    NavMeshAgent agent;

    public EnemyState currentState;
    public HealthSystem healthSystem;
    public Transform[] patrolPoints;
    public Transform player;
    public LayerMask playerLayer;
    private SphereCollider detectionCollider;
    public ParticleSystem gunShotEffect;

    public int damageValue;

    public float patrolSpeed = 2f;
    public float rotationSpeed = 5f;
    public float patrolWaitTime = 2f;
    public float idleTime = 3f;
    public float patrolTime = 3f;
    public float shootTime;

    private float idleTimer;
    private float patrolTimer;
    private float shootTimer;
    private int currentPatrolIndex;

    public bool playerDetected = false;

    public float posZ;
    public float detectionRadius = 10f;

    float distanceToPlayer;


    void Start()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        currentState = EnemyState.Patrol;

        currentPatrolIndex = 0;
        idleTimer = idleTime;
        patrolTimer = patrolTime;
        shootTimer = shootTime;

        detectionCollider = gameObject.AddComponent<SphereCollider>();
        detectionCollider.radius = detectionRadius;
        detectionCollider.isTrigger = true;
        detectionCollider.center = new Vector3(0f, 0f, posZ);

        
    }
    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Patrol:
                Patrol();
                break;
            case EnemyState.Shoot:
                ShootState();
                break;
        }

        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            healthSystem = player.GetComponent<HealthSystem>();
        }

        if (playerDetected)
        {
            distanceToPlayer = Vector3.Distance(transform.position, player.position);
            agent.SetDestination(player.position);
            Quaternion lookRotation = Quaternion.LookRotation(player.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);

            if (distanceToPlayer < 15f)
            {
                agent.isStopped = true;
                currentState = EnemyState.Shoot;
                anim.SetBool("isWalking", false);
                anim.SetBool("isShooting", true);
            }
            else
            {
                currentState = EnemyState.Patrol;
                agent.isStopped = false;
            }
        }
        else
        {
            currentState = EnemyState.Patrol;
            agent.isStopped = false;
        }
    }

    void Idle()
    {
        idleTimer -= Time.deltaTime;

        if (idleTimer <= 0f)
        {
            currentState = EnemyState.Patrol;
            idleTimer = idleTime;
            Invoke("StartPatrol", 0f);

        }

        agent.speed = 0;
    }

    void Patrol()
    {
        anim.SetBool("isWalking", true);
        agent.destination = patrolPoints[currentPatrolIndex].position;
        agent.speed = 3.5f;
        if (Vector3.Distance(transform.position, patrolPoints[currentPatrolIndex].position) < 1f)
        {
            if (patrolTimer <= 0)
            {
                currentState = EnemyState.Idle;

                currentPatrolIndex++;
                if (currentPatrolIndex == patrolPoints.Length)
                {
                    currentPatrolIndex = 0;
                }
                patrolTimer = patrolTime;
            }
            else
            {
                patrolTimer -= Time.deltaTime;
                Invoke("StartIdle", 0f);
            }
        }

    }

    void ShootState()
    {
        LookAtPlayer();
        
        Firing();
    }

    public void PlayGunShot()
    {
        gunShotEffect.Play();
    }

    void LookAtPlayer()
    {
        Vector3 targetPosition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        transform.LookAt(targetPosition);
    }

    void Firing()
    {
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            healthSystem.TakeDamage(damageValue);
            shootTimer = shootTime;
            anim.SetBool("isShooting", true);
        }
    }

    void StartIdle()
    {
        currentState = EnemyState.Idle;
        anim.SetBool("isWalking", false);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerDetected = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerDetected = false;
            anim.SetBool("isShooting", false);
            //Invoke("StartPatrol", 0f);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = playerDetected ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(transform.position + transform.forward * posZ, detectionRadius);

        if (playerDetected)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position + new Vector3(0f, 0f, detectionCollider.center.z), player.position);
        }
    }

    void StartPatrol()
    {
        currentState = EnemyState.Patrol;
    }
}
