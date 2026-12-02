using UnityEngine;

public class WeaponShoot : MonoBehaviour
{
    [Header("Disparo y Fuerza")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletForce = 30f;

    [Header("Cooldown")]
    public float fireCooldown = 0.5f; // 0.5 = 2 disparos por segundo | 1.0 = 1 disparo por segundo
    private float nextFireTime = 0f;

    [Header("Sonido")]
    public AudioSource shootAudioSource;
    public AudioClip shootClip;

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Cambia GetMouseButtonDown(0) por GetMouseButton(0) si quieres que dispare manteniendo apretado el clic
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            Disparar();
        }
    }

    void Disparar()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(firePoint.forward * bulletForce, ForceMode.Impulse);
            }
        }

        if (shootAudioSource != null && shootClip != null)
        {
            shootAudioSource.PlayOneShot(shootClip);
        }
    }
}