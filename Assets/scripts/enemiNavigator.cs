using UnityEngine;
using UnityEngine.AI;

public class EnemyNavigation : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform target;

    public Animator enemyAnimator;

    public bool isDead = false;

    //musica

    [Header("Sonido al caminar")]
    public AudioSource audioSource;
    public AudioClip walkClip;
    public float stepInterval = 0.45f;
    private float nextStepTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        target = GameObject.FindGameObjectWithTag("Player").transform;

        InvokeRepeating("UpdateTarget", 3f, 2f);

        enemyAnimator = GetComponentInChildren<Animator>();

        // Configuración de velocidad y escala según el tag del enemigo

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (CompareTag("EnemyFast"))
        {
            stepInterval = 0.25f; // Pasos más rápidos
        }
        else if (CompareTag("EnemyTank"))
        {
            stepInterval = 0.75f; // Pasos más lentos y pesados
        }
        else
        {
            stepInterval = 0.45f; // Ritmo normal ("Enemy")
        }
    }


    void Update()
    {
        if (isDead)
        {
            agent.isStopped = true;
            return;
        }
        if (agent.velocity.magnitude > 0.1)
        {
            enemyAnimator.SetBool("IsMoving", true);
        }
        else
        {
            enemyAnimator.SetBool("IsMoving", false);
        }

        //musica

        bool isMoving = !isDead && agent != null && agent.velocity.magnitude > 0.1f;

        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("IsMoving", isMoving);
        }

        if (isMoving && audioSource != null && walkClip != null && Time.time >= nextStepTime)
        {
            audioSource.PlayOneShot(walkClip);
            nextStepTime = Time.time + stepInterval;
        }
    }

    private void UpdateTarget()
    {
        agent.destination = target.position;
        if (agent.speed > 0.1)
        {
            enemyAnimator.SetBool("IsMoving", true);
        }
        else
        {
            enemyAnimator.SetBool("IsMoving", false);
        }
    }
    public void Die()
    {
        Debug.Log("Enemy has died!");
        enemyAnimator.SetTrigger("Die");
        agent.isStopped = true;
        isDead = true;
    }

}