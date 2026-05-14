using UnityEngine;
using System.Collections;
using TMPro; // Importante per usare TextMeshPro

public class TypingEffect3 : MonoBehaviour
{
    // Riferimento al componente TextMeshPro
    private TextMeshProUGUI tmpText3;

    // Aggiungi una durata per la dissolvenza (Fade Out)
    public float fadeOutDuration3 = 2.0f; 

    public GameObject box_testo; // Questo campo non è usato nello script attuale, ma lo lascio.
    
    [Tooltip("La velocità con cui compaiono i caratteri (es. 0.05f per un testo rapido)")]
    public float typingSpeed3= 0.05f;

    [Tooltip("Uffa... sara' qui... da qualche parte...")]
    [TextArea(3, 10)]
    public string fullText3;

    void Start()
    {
        // Ottiene il componente TextMeshProUGUI sull'oggetto
        tmpText3 = GetComponent<TextMeshProUGUI>();
        
        // Avvia la Coroutine principale che gestisce la sequenza:
        // 1. Digitazione
        // 2. Dissolvenza
        StartCoroutine(TextSequence3());
    }

    // NUOVA Coroutine per gestire l'intera sequenza
    private IEnumerator TextSequence3()
    {
        // Avvia la digitazione e aspetta che finisca
        yield return StartCoroutine(ShowTextSequentially3());

        // *OPZIONALE: Aggiungi una breve pausa dopo la digitazione*
        yield return new WaitForSeconds(1.0f); 

        // Avvia la dissolvenza: da Alpha 1 (visibile) a Alpha 0 (invisibile),
        // e aspetta che finisca.
        yield return StartCoroutine(Fade3(1f, 0f, fadeOutDuration3));

        // *OPZIONALE: Disattiva l'oggetto testo dopo la scomparsa*
        // gameObject.SetActive(false); 
    }

    private IEnumerator ShowTextSequentially3()
    {
        tmpText3.text = "";
        tmpText3.alpha = 1f; // Assicura che sia completamente visibile prima di iniziare a digitare

        foreach (char letter in fullText3.ToCharArray())
        {
            tmpText3.text += letter;
            yield return new WaitForSeconds(typingSpeed3);
        }
    }


    private IEnumerator Fade3(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;

        // Imposta l'Alpha iniziale (utile se si chiama Fade da uno stato intermedio)
        tmpText3.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Usa Math.Lerp per interpolare la trasparenza
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            
            // Lavora direttamente sulla proprietà 'alpha' di TextMeshPro
            tmpText3.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        tmpText3.alpha = endAlpha;
        box_testo.SetActive(false);
        
    }
}