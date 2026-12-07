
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

//    [Header("Monedas / Puntuación")]
//    public int coins = 0;
//    public TextMeshProUGUI coinsText;
//    public bool usarVictoriaPorMonedas = false;

//    [Header("Barra y Niveles (LVL)")]
//    public Image xpBar;
//    public TextMeshProUGUI xpText;                  // Muestra "LVL 1 | 0 / 7" (si está vacío, se crea solo)
//    public int nivelActual = 1;                     // Empieza en Nivel 1
//    public bool contarEnemigosAutomatico = true;    // Toma la cantidad inicial de enemigos en escena
//    public int xpNecesariaManual = 5;               // Se usa si desmarcas la opción de arriba
//    public int incrementoXpPorNivel = 0;            // Opcional: suma más enemigos requeridos al subir de nivel (ej: 2)

//    private int xpActual = 0;
//    private int xpTotalNivel = 0;

//    [Header("Sonido en cada golpe de enemigos")]
//    public AudioSource deathAudioSource;
//    public AudioClip deathClip;

//    [Header("Sonido al recoger moneda")]
//    public AudioSource coinAudioSource;
//    public AudioClip coinPickupClip;

//    public void PlayCoinSound()
//    {
//        if (coinAudioSource != null && coinPickupClip != null)
//        {
//            coinAudioSource.PlayOneShot(coinPickupClip);
//        }
//    }

//    void Start()
//    {
//        currentHealth = maxHealth;

//        if (xpText == null)
//        {
//            CrearTextoContadorAutomatico();
//        }

//        if (contarEnemigosAutomatico)
//        {
//            receiveDamage[] enemigosEnEscena = FindObjectsByType<receiveDamage>(FindObjectsInactive.Include, FindObjectsSortMode.None);
//            xpTotalNivel = Mathf.Max(1, enemigosEnEscena.Length);
//        }
//        else
//        {
//            xpTotalNivel = Mathf.Max(1, xpNecesariaManual);
//        }

//        UpdateUI();
//    }

//    private void CrearTextoContadorAutomatico()
//    {
//        Canvas canvas = FindFirstObjectByType<Canvas>();
//        if (canvas == null) return;

//        Transform padreUI = canvas.transform.Find("HUDpanel");
//        if (padreUI == null) padreUI = canvas.transform;

//        GameObject textObj = new GameObject("ContadorNivelTMP", typeof(RectTransform));
//        textObj.transform.SetParent(padreUI, false);

//        xpText = textObj.AddComponent<TextMeshProUGUI>();
//        xpText.fontSize = 32;
//        xpText.color = Color.white;
//        xpText.alignment = TextAlignmentOptions.Left;

//        RectTransform rt = textObj.GetComponent<RectTransform>();
//        rt.anchorMin = new Vector2(0f, 1f);
//        rt.anchorMax = new Vector2(0f, 1f);
//        rt.pivot = new Vector2(0f, 1f);
//        rt.anchoredPosition = new Vector2(30f, -150f);
//        rt.sizeDelta = new Vector2(380f, 50f);
//    }

//    public void RegistrarNuevoEnemigo()
//    {
//        if (contarEnemigosAutomatico && nivelActual == 1)
//        {
//            xpTotalNivel++;
//            UpdateUI();
//        }
//    }

//    public void TakeDamage(int damage)
//    {
//        currentHealth -= damage;
//        if (currentHealth < 0) currentHealth = 0;

//        PlayEnemyCollisionSound();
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

//        if (usarVictoriaPorMonedas && coins >= 5)
//        {
//            GameManager.Instance.TriggerVictory();
//        }
//    }

//    public void AddExperience(int amount)
//    {
//        xpActual += contarEnemigosAutomatico ? 1 : amount;

//        // Mientras la experiencia alcance o supere el total, sube de nivel y reinicia la barra
//        while (xpActual >= xpTotalNivel)
//        {
//            xpActual -= xpTotalNivel;
//            nivelActual++;
//            xpTotalNivel = Mathf.Max(1, xpTotalNivel + incrementoXpPorNivel);
//        }

//        UpdateUI();
//    }

//    void UpdateUI()
//    {
//        // Vida
//        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;
//        if (healthText != null) healthText.text = currentHealth.ToString();
//        if (healthBar != null)
//        {
//            healthBar.fillAmount = healthRatio;
//            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
//        }

//        // Monedas
//        if (coinsText != null) coinsText.text = coins.ToString();

//        // Barra de Experiencia y Texto de Nivel
//        float xpRatio = (xpTotalNivel > 0) ? (float)xpActual / xpTotalNivel : 0f;
//        if (xpBar != null)
//        {
//            xpBar.fillAmount = xpRatio;
//        }
//        if (xpText != null)
//        {
//            xpText.text = $"LVL {nivelActual}  ({xpActual} / {xpTotalNivel})";
//        }
//    }

//    private void PlayEnemyCollisionSound()
//    {
//        if (deathAudioSource != null && deathClip != null)
//        {
//            deathAudioSource.PlayOneShot(deathClip);
//        }
//    }
//}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    private const string CLAVE_COINS = "Partida_Coins";
    private const string CLAVE_KILLS = "Partida_Kills";
    private const string CLAVE_LVL = "Partida_LVL";

    [Header("Vida")]
    public int maxHealth = 200;
    public int currentHealth;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    [Header("Monedas / Puntuación (Victoria)")]
    public int coins = 0;
    public int monedasParaGanar = 5;
    public TextMeshProUGUI coinsText;
    public bool usarVictoriaPorMonedas = true;

    [Header("Barra y Niveles (LVL)")]
    public Image xpBar;
    public TextMeshProUGUI xpText;
    public int nivelActual = 1;
    public bool contarEnemigosAutomatico = true;
    public int xpNecesariaManual = 5;
    public int incrementoXpPorNivel = 0;

    [Header("Textos de Guardado (Main Menu, Victory, Defeat, Pause)")]
    public TextMeshProUGUI[] textosGuardado;

    private int xpActual = 0;
    private int xpTotalNivel = 0;
    private int killsPartida = 0;
    private bool partidaTerminada = false;

    [Header("Sonido en cada golpe de enemigos")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    void Start()
    {
        currentHealth = maxHealth;
        partidaTerminada = false;

        if (contarEnemigosAutomatico)
        {
            receiveDamage[] enemigosEnEscena = FindObjectsByType<receiveDamage>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            xpTotalNivel = Mathf.Max(1, enemigosEnEscena.Length);
        }
        else
        {
            xpTotalNivel = Mathf.Max(1, xpNecesariaManual);
        }

        CargarDatosPartida();
        UpdateUI();
    }

    private void CargarDatosPartida()
    {
        coins = PlayerPrefs.GetInt(CLAVE_COINS, 0);
        killsPartida = PlayerPrefs.GetInt(CLAVE_KILLS, 0);
        nivelActual = PlayerPrefs.GetInt(CLAVE_LVL, 1);

        ActualizarTextosGuardado();
    }

    public void GuardarDatosPartida()
    {
        PlayerPrefs.SetInt(CLAVE_COINS, coins);
        PlayerPrefs.SetInt(CLAVE_KILLS, killsPartida);
        PlayerPrefs.SetInt(CLAVE_LVL, nivelActual);
        PlayerPrefs.Save();

        ActualizarTextosGuardado();
    }

    // Se ejecuta únicamente al pulsar los botones de Reiniciar o Menú Inicial
    public void ReiniciarEstadisticasGuardadas()
    {
        partidaTerminada = false;
        coins = 0;
        killsPartida = 0;
        xpActual = 0;
        nivelActual = 1;

        PlayerPrefs.SetInt(CLAVE_COINS, 0);
        PlayerPrefs.SetInt(CLAVE_KILLS, 0);
        PlayerPrefs.SetInt(CLAVE_LVL, 1);
        PlayerPrefs.DeleteKey(CLAVE_COINS);
        PlayerPrefs.DeleteKey(CLAVE_KILLS);
        PlayerPrefs.DeleteKey(CLAVE_LVL);
        PlayerPrefs.Save();

        ActualizarTextosGuardado();
        UpdateUI();
    }

    public void ActualizarTextosGuardado()
    {
        if (textosGuardado == null) return;

        string mensaje = $"LVL: {nivelActual}  |  Kills: {killsPartida}  |  Monedas: {coins}";

        foreach (TextMeshProUGUI txt in textosGuardado)
        {
            if (txt != null)
            {
                txt.text = mensaje;
            }
        }
    }

    private void FinalizarConEstado(bool victoria)
    {
        if (partidaTerminada) return;

        GuardarDatosPartida();
        ActualizarTextosGuardado();
        partidaTerminada = true;

        if (GameManager.Instance != null)
        {
            if (victoria) GameManager.Instance.TriggerVictory();
            else GameManager.Instance.TriggerDefeat();
        }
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
        if (partidaTerminada) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        PlayEnemyCollisionSound();
        UpdateUI();

        if (currentHealth <= 0)
        {
            FinalizarConEstado(false);
        }
    }

    public void AddCoins(int amount)
    {
        if (partidaTerminada) return;

        coins += amount;
        GuardarDatosPartida();
        UpdateUI();

        if (usarVictoriaPorMonedas && coins >= monedasParaGanar)
        {
            FinalizarConEstado(true);
        }
    }

    public void AddExperience(int amount)
    {
        if (partidaTerminada) return;

        int puntos = contarEnemigosAutomatico ? 1 : amount;
        xpActual += puntos;
        killsPartida += 1;

        while (xpActual >= xpTotalNivel)
        {
            xpActual -= xpTotalNivel;
            nivelActual++;
            xpTotalNivel = Mathf.Max(1, xpTotalNivel + incrementoXpPorNivel);
        }

        GuardarDatosPartida();
        UpdateUI();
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

        if (coinsText != null) coinsText.text = coins.ToString() + " coins";

        float xpRatio = (xpTotalNivel > 0) ? (float)xpActual / xpTotalNivel : 0f;
        if (xpBar != null) xpBar.fillAmount = xpRatio;
        if (xpText != null) xpText.text = $"LVL {nivelActual}  ({xpActual} / {xpTotalNivel})";
    }

    private void PlayEnemyCollisionSound()
    {
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }
}