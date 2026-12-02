using UnityEngine;

public class DisparoArma : MonoBehaviour
{
    [Header("1. Prefab y Punto de Salida")]
    public GameObject balaPrefab;      // Tu prefab de la bala
    public Transform spawnPoint;       // El objeto vacío en la punta del arma

    [Header("2. Balance y Fuerza")]
    public float fuerzaDisparo = 30f;  // Velocidad con la que sale la bala
    public float tiempoEntreDisparos = 0.5f; // Cooldown en segundos (0.5 = medio segundo)

    [Header("3. Sonido de Disparo")]
    public AudioSource audioSourceArma;
    public AudioClip sonidoDisparo;

    private float proximoDisparo = 0f;

    void Update()
    {
        // Si el juego está pausado o en Game Over, no deja disparar
        if (Time.timeScale == 0f) return;

        // Solo dispara si haces clic izquierdo Y ya pasó el tiempo de cooldown
        if (Input.GetMouseButtonDown(0) && Time.time >= proximoDisparo)
        {
            // Calcula cuándo será el siguiente disparo permitido
            proximoDisparo = Time.time + tiempoEntreDisparos;
            Disparar();
        }
    }

    void Disparar()
    {
        if (balaPrefab != null && spawnPoint != null)
        {
            // Crea la bala en la posición y dirección del SpawnPoint
            GameObject bala = Instantiate(balaPrefab, spawnPoint.position, spawnPoint.rotation);

            // Le aplica fuerza hacia adelante
            Rigidbody rb = bala.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(spawnPoint.forward * fuerzaDisparo, ForceMode.Impulse);
            }
        }

        // Reproduce el sonido del disparo sin cortar los anteriores
        if (audioSourceArma != null && sonidoDisparo != null)
        {
            audioSourceArma.PlayOneShot(sonidoDisparo);
        }
    }
}