using UnityEngine;
using System.Collections;
using TMPro;
using NUnit.Framework.Interfaces; // Importante per usare TextMeshPro

public class TypingEffect : MonoBehaviour
{
    // Riferimento al componente TextMeshPro
    private TextMeshProUGUI tmpText;
    public GameObject testo;
    

    // Aggiungi una durata per la dissolvenza (Fade Out)
    public float fadeOutDuration = 2.0f; 

    public GameObject box_testo;
    public GameObject buio;
    [Tooltip("La velocità con cui compaiono i caratteri (es. 0.05f per un testo rapido)")]
    public float typingSpeed = 0.05f;

    [Tooltip("Uffa... sara' qui... da qualche parte...")]
    [TextArea(3, 10)]
    public string fullText;

    void Start()
    {
        // Ottiene il componente TextMeshProUGUI sull'oggetto
        tmpText = GetComponent<TextMeshProUGUI>();
        buio.SetActive(true);
        // Avvia la Coroutine principale che gestisce la sequenza:
        // 1. Digitazione
        // 2. Dissolvenza
        StartCoroutine(TextSequence());
    }

    // NUOVA Coroutine per gestire l'intera sequenza
    private IEnumerator TextSequence()
    {
        
        // Avvia la digitazione e aspetta che finisca
        yield return StartCoroutine(ShowTextSequentially());

        // *OPZIONALE: Aggiungi una breve pausa dopo la digitazione*
        yield return new WaitForSeconds(1.0f); 

        // Avvia la dissolvenza: da Alpha 1 (visibile) a Alpha 0 (invisibile),
        // e aspetta che finisca.
        yield return StartCoroutine(Fade(1f, 0f, fadeOutDuration));

        // *OPZIONALE: Disattiva l'oggetto testo dopo la scomparsa*
        // gameObject.SetActive(false); 
    }


    private IEnumerator ShowTextSequentially()
    {   
        testo.SetActive(true);
        tmpText.text = "";
        tmpText.alpha = 1f; // Assicura che sia completamente visibile prima di iniziare a digitare

        foreach (char letter in fullText.ToCharArray())
        {
            tmpText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        testo.SetActive(false);
    }


    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;
        
        // Imposta l'Alpha iniziale (utile se si chiama Fade da uno stato intermedio)
        tmpText.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Usa Math.Lerp per interpolare la trasparenza
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            
            // Lavora direttamente sulla proprietà 'alpha' di TextMeshPro
            tmpText.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        tmpText.alpha = endAlpha;
        box_testo.SetActive(false);
        
    }
}