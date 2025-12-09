using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MechController : MonoBehaviour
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

    public GameObject mechObject;

    public EnemyState currentState;
    public HealthSystem healthSystem;
    public Transform[] patrolPoints;
    public Transform mech;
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

    public bool mechDetected = false;

    public float posZ;
    public float detectionRadius = 10f;

    float distanceToMech;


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

        mechObject = GameObject.FindWithTag("Mech");

        if (mechObject != null)
        {
            mech = mechObject.transform;
            healthSystem = mech.GetComponent<HealthSystem>();
        }

        if (mechDetected)
        {
            distanceToMech = Vector3.Distance(transform.position, mech.position);
            agent.SetDestination(mech.position);
            Quaternion lookRotation = Quaternion.LookRotation(mech.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);

            if (distanceToMech < 15f)
            {
                agent.isStopped = true;
                currentState = EnemyState.Shoot;
                anim.SetBool("isWalking", false);
                anim.SetBool("isShootin", true);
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

    public void PlayMechGunShot()
    {
        gunShotEffect.Play();
    }

    void LookAtPlayer()
    {
        Vector3 targetPosition = new Vector3(mech.transform.position.x, transform.position.y, mech.transform.position.z);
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
        if (other.CompareTag("Mech"))
        {
            mechDetected = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Mech"))
        {
            mechDetected = false;
            anim.SetBool("isShooting", false);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = mechDetected ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(transform.position + transform.forward * posZ, detectionRadius);

        if (mechDetected)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position + new Vector3(0f, 0f, detectionCollider.center.z), mech.position);
        }
    }

    void StartPatrol()
    {
        currentState = EnemyState.Patrol;
    }
}
