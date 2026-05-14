using UnityEngine;
using System.Collections;
using TMPro;
using NUnit.Framework; // Importante per usare TextMeshPro

public class TypingEffect1 : MonoBehaviour
{
    // Riferimento al componente TextMeshPro
    private TextMeshProUGUI tmpText1;

    // Aggiungi una durata per la dissolvenza (Fade Out)
    public float fadeOutDuration1 = 2.0f; 

     // Questo campo non è usato nello script attuale, ma lo lascio.
    public GameObject testo2;
    [Tooltip("La velocità con cui compaiono i caratteri (es. 0.05f per un testo rapido)")]
    public float typingSpeed1= 0.05f;

    [Tooltip("Uffa... sara' qui... da qualche parte...")]
    [TextArea(3, 10)]
    public string fullText1;
    public GameObject testo;

    void Start()
    {
        // Ottiene il componente TextMeshProUGUI sull'oggetto
        tmpText1 = GetComponent<TextMeshProUGUI>();
        
        // Avvia la Coroutine principale che gestisce la sequenza:
        // 1. Digitazione
        // 2. Dissolvenza
        StartCoroutine(TextSequence1());
    }

    // NUOVA Coroutine per gestire l'intera sequenza
    private IEnumerator TextSequence1()
    {
        // Avvia la digitazione e aspetta che finisca
        yield return StartCoroutine(ShowTextSequentially1());

        // *OPZIONALE: Aggiungi una breve pausa dopo la digitazione*
        yield return new WaitForSeconds(1.0f); 

        // Avvia la dissolvenza: da Alpha 1 (visibile) a Alpha 0 (invisibile),
        // e aspetta che finisca.
        yield return StartCoroutine(Fade1(1f, 0f, fadeOutDuration1));

        // *OPZIONALE: Disattiva l'oggetto testo dopo la scomparsa*
        // gameObject.SetActive(false); 
    }

    private IEnumerator ShowTextSequentially1()
    {
        testo.SetActive(true);
        tmpText1.text = "";
        tmpText1.alpha = 1f; // Assicura che sia completamente visibile prima di iniziare a digitare

        foreach (char letter in fullText1.ToCharArray())
        {
            tmpText1.text += letter;
            yield return new WaitForSeconds(typingSpeed1);
        }testo.SetActive(false);
    }


    private IEnumerator Fade1(float startAlpha, float endAlpha, float duration)
    {
        
        float timer = 0f;

        // Imposta l'Alpha iniziale (utile se si chiama Fade da uno stato intermedio)
        tmpText1.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Usa Math.Lerp per interpolare la trasparenza
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            
            // Lavora direttamente sulla proprietà 'alpha' di TextMeshPro
            tmpText1.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        tmpText1.alpha = endAlpha;
        testo2.SetActive(true);
        
    }
}