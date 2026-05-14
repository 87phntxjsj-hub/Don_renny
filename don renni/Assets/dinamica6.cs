using UnityEngine;
using System.Collections;
using TMPro; // Importante per usare TextMeshPro

public class TypingEffect6 : MonoBehaviour
{
    // Riferimento al componente TextMeshPro
    private TextMeshProUGUI tmpText6;
    public GameObject testo02;

    public GameObject testo;
    
    

    public GameObject box_testo;

    // Aggiungi una durata per la dissolvenza (Fade Out)
    public float fadeOutDuration6 = 2.0f; 

     // Questo campo non è usato nello script attuale, ma lo lascio.
    
    [Tooltip("La velocità con cui compaiono i caratteri (es. 0.05f per un testo rapido)")]
    public float typingSpeed6= 0.05f;

    [Tooltip("Uffa... sara' qui... da qualche parte...")]
    [TextArea(3, 10)]
    public string fullText6;

    void Start()
    {
        box_testo.SetActive(true);
        // Ottiene il componente TextMeshProUGUI sull'oggetto
        tmpText6 = GetComponent<TextMeshProUGUI>();
        
        
        // Avvia la Coroutine principale che gestisce la sequenza:
        // 1. Digitazione
        // 2. Dissolvenza
        StartCoroutine(TextSequence6());
    }

    // NUOVA Coroutine per gestire l'intera sequenza
    private IEnumerator TextSequence6()

    {
        // Avvia la digitazione e aspetta che finisca
        yield return StartCoroutine(ShowTextSequentially6());

        // *OPZIONALE: Aggiungi una breve pausa dopo la digitazione*
        yield return new WaitForSeconds(1.0f); 

        // Avvia la dissolvenza: da Alpha 1 (visibile) a Alpha 0 (invisibile),
        // e aspetta che finisca.
        yield return StartCoroutine(Fade6(1f, 0f, fadeOutDuration6));

        // *OPZIONALE: Disattiva l'oggetto testo dopo la scomparsa*
        // gameObject.SetActive(false); 
    }

    private IEnumerator ShowTextSequentially6()
    {testo.SetActive(true);
        tmpText6.text = "";
        tmpText6.alpha = 1f; // Assicura che sia completamente visibile prima di iniziare a digitare

        foreach (char letter in fullText6.ToCharArray())
        {
            tmpText6.text += letter;
            yield return new WaitForSeconds(typingSpeed6);
        }testo.SetActive(false);
    }


    private IEnumerator Fade6(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;

        // Imposta l'Alpha iniziale (utile se si chiama Fade da uno stato intermedio)
        tmpText6.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Usa Math.Lerp per interpolare la trasparenza
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            
            // Lavora direttamente sulla proprietà 'alpha' di TextMeshPro
            tmpText6.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        tmpText6.alpha = endAlpha;
        testo02.SetActive(true);
        
        
        
        
        
        
    }
}