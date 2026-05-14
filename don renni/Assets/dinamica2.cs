using UnityEngine;
using System.Collections;
using TMPro; // Importante per usare TextMeshPro

public class TypingEffect2 : MonoBehaviour
{
    // Riferimento al componente TextMeshPro
    private TextMeshProUGUI tmpText2;

    // Aggiungi una durata per la dissolvenza (Fade Out)
    public float fadeOutDuration2 = 2.0f;  // Questo campo non è usato nello script attuale, ma lo lascio.
    
    [Tooltip("La velocità con cui compaiono i caratteri (es. 0.05f per un testo rapido)")]
    public float typingSpeed2= 0.05f;
    public GameObject testo2;
    [Tooltip("Uffa... sara' qui... da qualche parte...")]
    [TextArea(3, 10)]
    public string fullText2;

    void Start()
    {
        // Ottiene il componente TextMeshProUGUI sull'oggetto
        tmpText2 = GetComponent<TextMeshProUGUI>();
        
        // Avvia la Coroutine principale che gestisce la sequenza:
        // 1. Digitazione
        // 2. Dissolvenza
        StartCoroutine(TextSequence2());
    }

    // NUOVA Coroutine per gestire l'intera sequenza
    private IEnumerator TextSequence2()
    {
        // Avvia la digitazione e aspetta che finisca
        yield return StartCoroutine(ShowTextSequentially2());

        // *OPZIONALE: Aggiungi una breve pausa dopo la digitazione*
        yield return new WaitForSeconds(1.0f); 

        // Avvia la dissolvenza: da Alpha 1 (visibile) a Alpha 0 (invisibile),
        // e aspetta che finisca.
        yield return StartCoroutine(Fade2(1f, 0f, fadeOutDuration2));

        // *OPZIONALE: Disattiva l'oggetto testo dopo la scomparsa*
        // gameObject.SetActive(false); 
    }

    private IEnumerator ShowTextSequentially2()
    {
        tmpText2.text = "";
        tmpText2.alpha = 1f; // Assicura che sia completamente visibile prima di iniziare a digitare

        foreach (char letter in fullText2.ToCharArray())
        {
            tmpText2.text += letter;
            yield return new WaitForSeconds(typingSpeed2);
        }
    }


    private IEnumerator Fade2(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;

        // Imposta l'Alpha iniziale (utile se si chiama Fade da uno stato intermedio)
        tmpText2.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Usa Math.Lerp per interpolare la trasparenza
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            
            // Lavora direttamente sulla proprietà 'alpha' di TextMeshPro
            tmpText2.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        tmpText2.alpha = endAlpha;
        testo2.SetActive(true);
        
        
    }
}