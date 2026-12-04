using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;

public class receiveDamage : MonoBehaviour
{
    [Header("UI de Vida")]
    public TextMeshProUGUI healthText;
    public Image healthBarFill;
    public Color fullHealthColor = Color.green;
    public Color lowHealthColor = Color.red;

    [Header("Estadísticas y Ataque")]
    public int health = 100;
    public float alcanceAtaqueReal = 1.6f; // Distancia real en metros a la que pega
    public float cooldownAtaque = 0.8f;    // Tiempo entre golpes de este enemigo
    public EnemyNavigation enemyNavigation;

    [Header("Animación")]
    public Animator animator;

    private NavMeshAgent agent;
    private Transform playerTransform;
    private PlayerManager playerManager;
    private int damageToPlayer = 10;
    private float nextAttackTime = 0f;
    private int maxHealth;
    private bool isDead = false;

    [Header("Sonido al morir")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    [Header("Partículas al morir")]
    public ParticleSystem deathParticlesPrefab;
    public Vector3 particleOffset = new Vector3(0f, 1f, 0f);
    public float particleDestroyDelay = 3f;

    void Start()
    {
        if (enemyNavigation == null)
            enemyNavigation = GetComponent<EnemyNavigation>();

        if (animator == null)
            animator = GetComponent<Animator>();

        agent = GetComponent<NavMeshAgent>();

        // Busca al jugador automáticamente por su Tag "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerManager = playerObj.GetComponent<PlayerManager>();
        }

        ConfigurarPorTag();

        maxHealth = health;
        ActualizarUI();
    }

    void ConfigurarPorTag()
    {
        float speed = 3.5f;
        float escala = 1f;

        if (CompareTag("Enemy"))
        {
            health = 100;
            speed = 3.5f;
            escala = 1f;
            damageToPlayer = 10;
        }
        else if (CompareTag("EnemyTank"))
        {
            health = 250;
            speed = 1.8f;
            escala = 1.4f;
            damageToPlayer = 20;
        }
        else if (CompareTag("EnemyFast"))
        {
            health = 50;
            speed = 6.5f;
            escala = 0.75f;
            damageToPlayer = 8;
        }

        transform.localScale = new Vector3(escala, escala, escala);

        if (agent != null)
        {
            agent.speed = speed;
            // Se detiene un poco antes del alcance de ataque para asegurarse de pegar
            agent.stoppingDistance = Mathf.Max(0.5f, alcanceAtaqueReal - 0.5f);
        }
    }

    void Update()
    {
        if (isDead || playerTransform == null || playerManager == null)
            return;

        // Calcula la distancia horizontal (ignorando diferencias de altura por ser chiquito o grande)
        Vector3 posEnemigo = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 posJugador = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
        float distancia = Vector3.Distance(posEnemigo, posJugador);

        if (distancia <= alcanceAtaqueReal)
        {
            if (enemyNavigation != null)
                enemyNavigation.ChangeState(EnemyNavigation.EnemyState.Attacking);

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + cooldownAtaque;
                playerManager.TakeDamage(damageToPlayer);
            }
        }
        else
        {
            if (enemyNavigation != null && enemyNavigation.currentState == EnemyNavigation.EnemyState.Attacking)
                enemyNavigation.ChangeState(EnemyNavigation.EnemyState.Chasing);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Projectile"))
            return;

        Destroy(collision.gameObject);

        health = Mathf.Max(0, health - 25);
        ActualizarUI();

        if (health <= 0)
        {
            Die();
        }
    }

    void ActualizarUI()
    {
        if (healthText != null)
            healthText.text = health.ToString();

        if (healthBarFill != null && maxHealth > 0)
        {
            float healthRatio = (float)health / maxHealth;
            healthBarFill.fillAmount = healthRatio;
            healthBarFill.color = Color.Lerp(lowHealthColor, fullHealthColor, healthRatio);
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        foreach (Collider col in GetComponents<Collider>())
        {
            col.enabled = false;
        }

        SpawnDeathParticles();

        if (animator != null)
            animator.SetTrigger("Die");

        if (enemyNavigation != null)
            enemyNavigation.Die();

        // Reproduce el sonido de muerte si está configurado
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }

    private void SpawnDeathParticles()
    {
        if (deathParticlesPrefab == null) return;

        Vector3 spawnPos = transform.position + particleOffset;
        ParticleSystem spawnedParticles = Instantiate(deathParticlesPrefab, spawnPos, Quaternion.identity);

        // Opcional: ajusta tamaño según el Tag del enemigo
        float mult = 1f;
        if (CompareTag("EnemyTank")) mult = 1.4f;
        else if (CompareTag("EnemyFast")) mult = 0.8f;

        spawnedParticles.transform.localScale = Vector3.one * mult;
        spawnedParticles.Play();

        Destroy(spawnedParticles.gameObject, particleDestroyDelay);
        .
    }
}