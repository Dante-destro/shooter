using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class receiveDamage : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public int health = 100;
    public EnemyNavigation enemyNavigation;

    [Header("Animación")]
    public Animator animator;

    private NavMeshAgent agent;
    private bool isDead = false;

    void Start()
    {
        if (enemyNavigation == null)
            enemyNavigation = GetComponent<EnemyNavigation>();

        if (animator == null)
            animator = GetComponent<Animator>();

        agent = GetComponent<NavMeshAgent>();

        // Configura vida y velocidad según el Tag del objeto
        ConfigurarPorTag();

        if (healthText != null)
            healthText.text = health.ToString();
    }

    void ConfigurarPorTag()
    {
        float speed = 3.5f; // Velocidad por defecto

        if (CompareTag("Enemy"))
        {
            health = 100;
            speed = 3.5f;
        }
        else if (CompareTag("EnemyStrong")) // Asegúrate de crear este Tag en Unity
        {
            health = 250;
            speed = 1.8f;
        }
        else if (CompareTag("EnemySpeed")) // Asegúrate de crear este Tag en Unity
        {
            health = 50;
            speed = 6.5f;
        }

        if (agent != null)
        {
            agent.speed = speed;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Projectile"))
            return;

        Destroy(collision.gameObject);

        health = Mathf.Max(0, health - 25);

        if (healthText != null)
            healthText.text = health.ToString();

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        if (animator != null)
            animator.SetTrigger("Die");

        if (enemyNavigation != null)
            enemyNavigation.Die();
    }
}