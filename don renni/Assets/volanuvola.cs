using UnityEngine;

public class CloudMover : MonoBehaviour
{
    [Tooltip("Velocità di movimento della nuvola (unità Unity per secondo).")]
    public float moveSpeed = 5.0f; 

    [Tooltip("Distanza massima a cui la nuvola si muoverà prima di tornare indietro.")]
    public float resetDistance = 50.0f; 

    private Vector3 startPosition;

    void Start()
    {
        // Memorizza la posizione iniziale della nuvola nel momento in cui lo script viene avviato.
        startPosition = transform.position;
    }

    void Update()
    {
        // 1. Muovi la nuvola costantemente verso destra.
        // Usiamo Time.deltaTime per rendere il movimento indipendente dalla velocità dei frame.
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);

        // 2. Controlla se è il momento di teletrasportare la nuvola.
        // La condizione verifica se la nuvola ha superato la 'resetDistance' dalla posizione iniziale.
        if (transform.position.x > startPosition.x + resetDistance)
        {
            // Teletrasporta la nuvola alla sua posizione iniziale.
            ResetPosition();
        }
    }

    /// <summary>
    /// Teletrasporta la nuvola alla sua posizione iniziale (startPosition).
    /// </summary>
    void ResetPosition()
    {
        transform.position = startPosition;
    }
}