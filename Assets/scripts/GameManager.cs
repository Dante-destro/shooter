using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Paneles de UI")]
    public GameObject victoryPanel;
    public GameObject defeatPanel;
    public GameObject hudPanel;

    [Header("Menús Nuevos")]
    public GameObject mainMenuPanel;
    public GameObject pauseMenuPanel;

    private bool isGameOver = false;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);

        // Si existe un Menú Principal activo al iniciar, arranca pausado en el menú
        if (mainMenuPanel != null && mainMenuPanel.activeSelf)
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (hudPanel) hudPanel.SetActive(false);
        }
        else
        {
            Time.timeScale = 1f;
            if (victoryPanel) victoryPanel.SetActive(false);
            if (defeatPanel) defeatPanel.SetActive(false);
            if (hudPanel) hudPanel.SetActive(true);
        }

        // Inicia la corrutina que escucha la tecla Escape durante toda la partida
        StartCoroutine(EscucharTeclaPausa());
    }

    // Corrutina para pausar / reanudar con Escape
    private IEnumerator EscucharTeclaPausa()
    {
        while (true)
        {
            // Solo permite pausar si no terminó la partida y no estás en el Menú Principal
            bool enMenuPrincipal = (mainMenuPanel != null && mainMenuPanel.activeSelf);

            if (!isGameOver && !enMenuPrincipal && Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                    ReanudarJuego();
                else
                    PausarJuego();
            }

            // Espera al siguiente frame (funciona incluso cuando Time.timeScale == 0)
            yield return null;
        }
    }

    public void PausarJuego()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (hudPanel) hudPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReanudarJuego()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (hudPanel) hudPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;

        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (hudPanel) hudPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void TriggerVictory()
    {
        if (isGameOver) return;
        isGameOver = true;
        isPaused = false;

        if (hudPanel) hudPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (victoryPanel) victoryPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void TriggerDefeat()
    {
        if (isGameOver) return;
        isGameOver = true;
        isPaused = false;

        if (hudPanel) hudPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (defeatPanel) defeatPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    // --- BOTÓN 1: REINICIAR ---
    public void RestartGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        isGameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // --- BOTÓN 2: IR AL MENÚ PRINCIPAL ---
    public void IrAlMenuPrincipal()
    {
        Time.timeScale = 1f;
        isPaused = false;
        isGameOver = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}