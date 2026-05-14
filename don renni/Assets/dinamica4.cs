using UnityEngine;
using System.Collections;
using TMPro; // Importante per usare TextMeshPro

public class TypingEffect5 : MonoBehaviour
{
    // Riferimento al componente TextMeshPro
    private TextMeshProUGUI tmpText5;
    public GameObject puntoesclamtivo;
    public GameObject don;
    public string scriptattivare = "input_movimenti";
    private MonoBehaviour scriptdaattivare;
    public GameObject testo;
    
    
    // Aggiungi una durata per la dissolvenza (Fade Out)
    public float fadeOutDuration5 = 2.0f; 

     // Questo campo non è usato nello script attuale, ma lo lascio.
    public GameObject box_testo;
    [Tooltip("La velocità con cui compaiono i caratteri (es. 0.05f per un testo rapido)")]
    public float typingSpeed5= 0.05f;

    [Tooltip("Uffa... sara' qui... da qualche parte...")]
    [TextArea(3, 10)]
    public string fullText5;

    void Start()
    {
        // Ottiene il componente TextMeshProUGUI sull'oggetto
        tmpText5 = GetComponent<TextMeshProUGUI>();
        scriptdaattivare = don.GetComponent(scriptattivare) as MonoBehaviour;
        
        // Avvia la Coroutine principale che gestisce la sequenza:
        // 1. Digitazione
        // 2. Dissolvenza
        StartCoroutine(TextSequence5());
    }

    // NUOVA Coroutine per gestire l'intera sequenza
    private IEnumerator TextSequence5()
    {
        // Avvia la digitazione e aspetta che finisca
        yield return StartCoroutine(ShowTextSequentially5());

        // *OPZIONALE: Aggiungi una breve pausa dopo la digitazione*
        yield return new WaitForSeconds(1.0f); 

        // Avvia la dissolvenza: da Alpha 1 (visibile) a Alpha 0 (invisibile),
        // e aspetta che finisca.
        yield return StartCoroutine(Fade5(1f, 0f, fadeOutDuration5));

        // *OPZIONALE: Disattiva l'oggetto testo dopo la scomparsa*
        // gameObject.SetActive(false); 
    }

    private IEnumerator ShowTextSequentially5()
    {testo.SetActive(true);
        tmpText5.text = "";
        tmpText5.alpha = 1f; // Assicura che sia completamente visibile prima di iniziare a digitare

        foreach (char letter in fullText5.ToCharArray())
        {
            tmpText5.text += letter;
            yield return new WaitForSeconds(typingSpeed5);
        }testo.SetActive(false);
    }


    private IEnumerator Fade5(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;
        
        // Imposta l'Alpha iniziale (utile se si chiama Fade da uno stato intermedio)
        tmpText5.alpha = startAlpha;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            // Usa Math.Lerp per interpolare la trasparenza
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            
            // Lavora direttamente sulla proprietà 'alpha' di TextMeshPro
            tmpText5.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        tmpText5.alpha = endAlpha;
        box_testo.SetActive(false);
        puntoesclamtivo.SetActive(false);
        scriptdaattivare.enabled = true;
        
    }
}