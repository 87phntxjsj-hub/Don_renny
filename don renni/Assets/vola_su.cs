using UnityEngine;

public class MoveUpAndTeleportDown : MonoBehaviour
{
    // Variabili pubbliche che puoi modificare nell'Inspector di Unity
    public float moveDistance = 5f;  // La distanza che l'oggetto percorrerà verso l'alto
    public float moveSpeed = 1f;     // La velocità di salita

    private Vector3 startPosition;   // La posizione iniziale (punto di teletrasporto)
    private Vector3 topPosition;     // La posizione massima raggiunta

    void Start()
    {
        // Salva la posizione iniziale
        startPosition = transform.position;
        
        // Calcola la posizione massima che verrà raggiunta
        topPosition = startPosition + new Vector3(0, moveDistance, 0);
    }

    void Update()
    {
        // Sposta l'oggetto verso l'alto
        transform.position = Vector3.MoveTowards(transform.position, topPosition, moveSpeed * Time.deltaTime);

        // Controlla se l'oggetto ha raggiunto la posizione massima
        if (transform.position == topPosition)
        {
            // Teletrasporto: reimposta immediatamente la posizione a quella iniziale
            transform.position = startPosition;
            
            // Nota: Se vuoi un piccolo ritardo prima del teletrasporto, 
            // puoi usare le coroutine (come spiegato di seguito).
        }
    }
}