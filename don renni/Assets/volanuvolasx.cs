using UnityEngine;

public class CloudMoversx : MonoBehaviour
{
    [Tooltip("Velocità di movimento della nuvola (unità Unity per secondo).")]
    public float moveSpeed = 5.0f; 

    [Tooltip("Distanza massima a cui la nuvola si muoverà prima di tornare indietro.")]
    public float resetDistance = 50.0f; 

    private Vector3 startPosition;

    void Start()
    {
        // Memorizza la posizione iniziale.
        startPosition = transform.position;
    }

    void Update()
    {
        // 1. Muovi la nuvola costantemente verso sinistra.
        // CAMBIAMENTO: Usiamo Vector3.left invece di Vector3.right.
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

        // 2. Controlla se è il momento di teletrasportare la nuvola.
        // CAMBIAMENTO: Verifichiamo se la posizione X è MINORE della posizione iniziale MENO la distanza di reset.
        if (transform.position.x < startPosition.x - resetDistance)
        {
            // Teletrasporta la nuvola alla sua posizione iniziale.
            ResetPosition();
        }
    }

    void ResetPosition()
    {
        transform.position = startPosition;
    }
}