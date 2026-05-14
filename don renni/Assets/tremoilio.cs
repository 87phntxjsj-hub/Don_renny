using UnityEngine;
using System.Collections; // ✨ IMPORTANTE: DEVI INCLUDERE QUESTO PER LE COROUTINE

public class Tremolio : MonoBehaviour
{
    // La scala target per l'ingrandimento
    public Vector3 nuova_scala = new Vector3(4f, 4f, 1f);
    public float tempo = 1f;
    private Vector3 scala_originale;

    void Start()
    {
        scala_originale = transform.localScale;
        
        // ✨ AVVIA LA COROUTINE per eseguire il ciclo con i ritardi
        StartCoroutine(CicloDiScala());
    }

    // 🛑 Rimuovi il codice del ritardo da Update(). 
    // Update() ora non è necessario per questo specifico scopo.
    
    
    // 👇 QUESTA FUNZIONE È UNA COROUTINE (IEnumerator) e PUÒ usare yield return
    private IEnumerator CicloDiScala()
    {
        // Ciclo infinito per ripetere l'azione
        while (true) 
        {
            // 1. Imposta la NUOVA SCALA (ingrandisci)
            transform.localScale = nuova_scala;
            
            // 2. ⏳ METTI IN PAUSA PER 5 SECONDI (Delay)
            yield return new WaitForSeconds(tempo);
            
            // 3. Imposta la SCALA ORIGINALE (ripristina)
            transform.localScale = scala_originale;
            
            // 4. ⏳ METTI IN PAUSA PER ALTRI 5 SECONDI (Delay) prima di ricominciare
            yield return new WaitForSeconds(tempo);
        }
    }
}
