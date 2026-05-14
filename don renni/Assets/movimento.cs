using UnityEngine;
using System.Collections;

public class MovimentoCiclico1 : MonoBehaviour
{
    // L'altezza massima (ampiezza) del movimento
    public float altezzaMassima = 0.5f; 

    // La velocità del ciclo (più è alto, più veloce si muove)
    public float velocitaCiclo = 1f;

    // L'asse Y iniziale dell'oggetto
    private float startY; 

    void Start()
    {
        // Salva la posizione Y iniziale dell'oggetto
        startY = transform.position.y;
    }

    // Update viene chiamato ad ogni frame
    void Update()
    {
        // 1. Calcola il valore sinusoidale
        // Mathf.Sin(tempo) produce un valore che oscilla tra -1 e 1
        // Time.time è il tempo totale trascorso dall'inizio del gioco
        float newY = Mathf.Sin(Time.time * velocitaCiclo);

        // 2. Mappa il valore per ottenere la posizione finale
        // Moltiplica l'oscillazione per l'altezzaMassima e aggiungi la Y iniziale
        float finalY = startY + (newY * altezzaMassima);

        // 3. Applica la nuova posizione
        transform.position = new Vector3(transform.position.x, finalY, transform.position.z);
    }
}