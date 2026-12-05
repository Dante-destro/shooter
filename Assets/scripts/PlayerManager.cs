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
    public bool usarVictoriaPorMonedas = false;

    [Header("Barra y Niveles (LVL)")]
    public Image xpBar;
    public TextMeshProUGUI xpText;                  // Muestra "LVL 1 | 0 / 7" (si está vacío, se crea solo)
    public int nivelActual = 1;                     // Empieza en Nivel 1
    public bool contarEnemigosAutomatico = true;    // Toma la cantidad inicial de enemigos en escena
    public int xpNecesariaManual = 5;               // Se usa si desmarcas la opción de arriba
    public int incrementoXpPorNivel = 0;            // Opcional: suma más enemigos requeridos al subir de nivel (ej: 2)

    private int xpActual = 0;
    private int xpTotalNivel = 0;

    [Header("Sonido en cada golpe de enemigos")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    [Header("Sonido al recoger moneda")]
    public AudioSource coinAudioSource;
    public AudioClip coinPickupClip;

    public void PlayCoinSound()
    {
        if (coinAudioSource != null && coinPickupClip != null)
        {
            coinAudioSource.PlayOneShot(coinPickupClip);
        }
    }

    void Start()
    {
        currentHealth = maxHealth;

        if (xpText == null)
        {
            CrearTextoContadorAutomatico();
        }

        if (contarEnemigosAutomatico)
        {
            receiveDamage[] enemigosEnEscena = FindObjectsByType<receiveDamage>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            xpTotalNivel = Mathf.Max(1, enemigosEnEscena.Length);
        }
        else
        {
            xpTotalNivel = Mathf.Max(1, xpNecesariaManual);
        }

        UpdateUI();
    }

    private void CrearTextoContadorAutomatico()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Transform padreUI = canvas.transform.Find("HUDpanel");
        if (padreUI == null) padreUI = canvas.transform;

        GameObject textObj = new GameObject("ContadorNivelTMP", typeof(RectTransform));
        textObj.transform.SetParent(padreUI, false);

        xpText = textObj.AddComponent<TextMeshProUGUI>();
        xpText.fontSize = 32;
        xpText.color = Color.white;
        xpText.alignment = TextAlignmentOptions.Left;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(30f, -150f);
        rt.sizeDelta = new Vector2(380f, 50f);
    }

    public void RegistrarNuevoEnemigo()
    {
        if (contarEnemigosAutomatico && nivelActual == 1)
        {
            xpTotalNivel++;
            UpdateUI();
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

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

        if (usarVictoriaPorMonedas && coins >= 5)
        {
            GameManager.Instance.TriggerVictory();
        }
    }

    public void AddExperience(int amount)
    {
        xpActual += contarEnemigosAutomatico ? 1 : amount;

        // Mientras la experiencia alcance o supere el total, sube de nivel y reinicia la barra
        while (xpActual >= xpTotalNivel)
        {
            xpActual -= xpTotalNivel;
            nivelActual++;
            xpTotalNivel = Mathf.Max(1, xpTotalNivel + incrementoXpPorNivel);
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        // Vida
        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;
        if (healthText != null) healthText.text = currentHealth.ToString();
        if (healthBar != null)
        {
            healthBar.fillAmount = healthRatio;
            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
        }

        // Monedas
        if (coinsText != null) coinsText.text = coins.ToString();

        // Barra de Experiencia y Texto de Nivel
        float xpRatio = (xpTotalNivel > 0) ? (float)xpActual / xpTotalNivel : 0f;
        if (xpBar != null)
        {
            xpBar.fillAmount = xpRatio;
        }
        if (xpText != null)
        {
            xpText.text = $"LVL {nivelActual}  ({xpActual} / {xpTotalNivel})";
        }
    }

    private void PlayEnemyCollisionSound()
    {
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }
}