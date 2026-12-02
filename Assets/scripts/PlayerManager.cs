//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;

//public class PlayerManager : MonoBehaviour
//{
//    [Header("Vida")]
//    public int maxHealth = 200;
//    public int currentHealth;
//    public TextMeshProUGUI healthText;
//    public Image healthBar;

//    [Header("Daño de enemigos")]
//    public float damageCooldown = 0.6f; // Evita recibir daño múltiple en milisegundos
//    private float nextDamageTime = 0f;

//    [Header("Monedas / Puntuación")]
//    public int coins = 0;
//    public TextMeshProUGUI coinsText;

//    void Start()
//    {
//        currentHealth = maxHealth;
//        UpdateUI();
//    }

//    public void TakeDamage(int damage)
//    {
//        currentHealth -= damage;
//        if (currentHealth < 0) currentHealth = 0;

//        UpdateUI();

//        if (currentHealth <= 0)
//        {
//            GameManager.Instance.TriggerDefeat();
//        }
//    }

//    public void AddCoins(int amount)
//    {
//        coins += amount;
//        UpdateUI();

//        if (coins >= 5)
//        {
//            GameManager.Instance.TriggerVictory();
//        }
//    }

//    void UpdateUI()
//    {
//        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;

//        if (healthText != null) healthText.text = currentHealth.ToString();

//        if (healthBar != null)
//        {
//            healthBar.fillAmount = healthRatio;
//            // Cambia progresivamente de rojo (0) a verde (1)
//            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
//        }

//        if (coinsText != null) coinsText.text = coins.ToString();
//    }

//    private void OnControllerColliderHit(ControllerColliderHit hit)
//    {
//        if (Time.time < nextDamageTime) return;

//        if (hit.gameObject.CompareTag("Enemy"))
//        {
//            nextDamageTime = Time.time + damageCooldown;
//            TakeDamage(10);
//        }
//        else if (hit.gameObject.CompareTag("EnemyFast"))
//        {
//            nextDamageTime = Time.time + damageCooldown;
//            TakeDamage(8); // Puedes cambiarlo a 10 si quieres que haga lo mismo
//        }
//        else if (hit.gameObject.CompareTag("EnemyTank"))
//        {
//            nextDamageTime = Time.time + damageCooldown;
//            TakeDamage(20); // Golpe más fuerte por ser tanque
//        }
//    }
//}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 200;
    public int currentHealth;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    [Header("Monedas / Puntuación")]
    public int coins = 0;
    public TextMeshProUGUI coinsText;

    [Header("Sonido en cada golpe de enemigos")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        // Reproduce el sonido cada vez que recibes daño (incluso en el golpe mortal)
        PlayEnemyCollisionSound();

        UpdateUI();

        if (currentHealth <= 0)
        {
            GameManager.Instance.TriggerDefeat();
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();

        if (coins >= 5)
        {
            GameManager.Instance.TriggerVictory();
        }
    }

    void UpdateUI()
    {
        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;

        if (healthText != null) healthText.text = currentHealth.ToString();

        if (healthBar != null)
        {
            healthBar.fillAmount = healthRatio;
            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
        }

        if (coinsText != null) coinsText.text = coins.ToString();
    }

    private void PlayEnemyCollisionSound()
    {
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }
}
