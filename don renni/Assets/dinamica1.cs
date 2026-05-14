using UnityEngine;
using System.Collections;
using TMPro; // Importante per usare TextMeshPro

public class TypingEffect4 : MonoBehaviour
{
    // Riferimento al componente TextMeshPro
    private TextMeshProUGUI tmpText4;

    // Aggiungi una durata per la dissolvenza (Fade Out)
    public float fadeOutDuration4 = 2.0f; 

     // Questo campo non è usato nello script attuale, ma lo lascio.
    public GameObject testo3;
    [Tooltip("La velocità con cui compaiono i caratteri (es. 0.05f per un testo rapido)")]
    public float typingSpeed4= 0.05f;

    public GameObject testo;
    
    

    [Tooltip("Uffa... sara' qui... da qualche parte...")]
    [TextArea(3, 10)]
    public string fullText4;

    void Start()
    {
        // Ottiene il componente TextMeshProUGUI sull'oggetto
        tmpText4 = GetComponent<TextMeshProUGUI>();
        
        // Avvia la Coroutine principale che gestisce la sequenza:
        // 1. Digitazione
        // 2. Dissolvenza
        StartCoroutine(TextSequence4());
    }

    // NUOVA Coroutine per gestire l'intera sequenza
    private IEnumerator TextSequence4()
    {
        // Avvia la digitazione e aspetta che finisca
        yield return StartCoroutine(ShowTextSequentially4());

        // *OPZIONALE: Aggiungi una breve pausa dopo la digitazione*
        yield return new WaitForSeconds(1.0f); 

        // Avvia la dissolvenza: da Alpha 1 (visibile) a Alpha 0 (invisibile),
        // e aspetta che finisca.
        yield return StartCoroutine(Fade4(1f, 0f, fadeOutDuration4));

        // *OPZIONALE: Disattiva l'oggetto testo dopo la scomparsa*
        // gameObject.SetActive(false); 
    }

    private IEnumerator ShowTextSequentially4()
    {testo.SetActive(true);
        tmpText4.text = "";
        tmpText4.alpha = 1f; // Assicura che sia completamente visibile prima di iniziare a digitare

        foreach (char letter in fullText4.ToCharArray())
        {
            tmpText4.text += letter;
            yield return new WaitForSeconds(typingSpeed4);
        }testo.SetActive(false);
    }


    private IEnumerator Fade4(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;
        
        // Imposta l'Alpha iniziale (utile se si chiama Fade da uno stato intermedio)
        tmpText4.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Usa Math.Lerp per interpolare la trasparenza
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            
            // Lavora direttamente sulla proprietà 'alpha' di TextMeshPro
            tmpText4.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        tmpText4.alpha = endAlpha;
        testo3.SetActive(true);
        
    }
}