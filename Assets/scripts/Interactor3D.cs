using UnityEngine;
using TMPro;

public class Interactor3D : MonoBehaviour
{
    [Header("Configuración del Raycast")]
    public float distanciaInteraccion = 3.5f; // Distancia corta para interactuar de cerca
    public KeyCode teclaInteractuar = KeyCode.E;

    [Header("UI en pantalla (opcional)")]
    public TMP_Text textoInteraccion; // Texto en el HUD (ej: "Presiona [E] para abrir")

    void Update()
    {
        // Rayo desde el centro exacto de la cámara hacia adelante
        Vector3 origen = Camera.main.transform.position;
        Vector3 direccion = Camera.main.transform.forward;
        Ray rayo = new Ray(origen, direccion);

        if (Physics.Raycast(rayo, out RaycastHit hit, distanciaInteraccion))
        {
            // Buscamos si el objeto golpeado (o su padre) tiene el script ObjetoInteractuable
            ObjetoInteractuable interactuable = hit.collider.GetComponentInParent<ObjetoInteractuable>();

            if (interactuable != null)
            {
                // Dibujo verde en la vista Scene (como en el Paso 1)
                Debug.DrawLine(origen, hit.point, Color.green);

                // Mostramos el mensaje en pantalla (como en el Paso 2)
                if (textoInteraccion != null)
                {
                    textoInteraccion.text = $"[{teclaInteractuar}] {interactuable.mensajePrompt}";
                }

                // Al presionar E, ejecutamos la acción del objeto
                if (Input.GetKeyDown(teclaInteractuar))
                {
                    interactuable.Interactuar();
                }

                return; // Salimos para no borrar el texto
            }
        }

        // Si no apuntamos a nada o no es interactuable:
        Debug.DrawRay(origen, direccion * distanciaInteraccion, Color.red);

        if (textoInteraccion != null)
        {
            textoInteraccion.text = "";
        }
    }
}