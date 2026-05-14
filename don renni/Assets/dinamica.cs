using UnityEngine;
using TMPro; //per i testi di unity
using System.Collections;

public class IntroTextAnimator : MonoBehaviour
{
    public GameObject sfondotesto;
    public GameObject audiolibreria;
    public GameObject scritte;
    public GameObject don;
    public string script="input_movimenti";
    private MonoBehaviour scriptMovimentoDaDisattivare;
    public GameObject boxtesto;
    public GameObject testo01;
    // Il testo che verrà mostrato
    [TextArea(3, 10)]
    public string fullText = "In un angolo remoto della Mancia,\n\n un uomo era in guerra con la realta'.\n\n Non in una battaglia di spade e lance,\n\n non ancora,\n\n ma in una quieta e testarda resistenza\n\n condotta tra pagine ingiallite\n\n e odore di pergamena antica.";

    [Header("Typewriter Settings")]
    // Velocità con cui appaiono le lettere 
    public float typingSpeed = 0.05f; 

    [Header("Fade Settings")]
    // Tempo che intercorre tra la fine della scrittura e l'inizio del Fade Out
    public float delayAfterTyping = 2f; 
    // Durata della dissolvenza in uscita
    public float fadeOutDuration = 3f; 

    private TextMeshProUGUI introText;

    void Start()
    {
        // 1. Ottiene il componente e si assicura che il testo sia inizialmente vuoto e trasparente
        introText = GetComponent<TextMeshProUGUI>();
        introText.text = "";
        introText.alpha = 0f; // Imposta la trasparenza iniziale a 0 (invisibile)
        scriptMovimentoDaDisattivare = don.GetComponent(script) as MonoBehaviour;
        audiolibreria.SetActive(true);
        StartCoroutine(EseguiDopoRitardo());
        // 2. Avvia la Coroutine principale
        
    }
    IEnumerator EseguiDopoRitardo()
    {

        yield return new WaitForSeconds(5f);
        scritte.SetActive(true);
        StartCoroutine(AnimateIntroSequence());
    }
    IEnumerator AnimateIntroSequence()
    {

        // Rende il testo completamente opaco )
        introText.alpha = 1f; 
        
        // Coroutine per la scrittura
        yield return StartCoroutine(TypeText(fullText));

        // --- PARTE 3: ATTESA
        yield return new WaitForSeconds(delayAfterTyping);

        // --- PARTE 4: FADE OUT 
        yield return StartCoroutine(Fade(1f, 0f, fadeOutDuration));

        // --- PARTE 5: FINE SEQUENZA
        gameObject.SetActive(false); // Disattiva l'oggetto una volta finito
    }

    IEnumerator TypeText(string textToType)
    {
        for (int i = 0; i <= textToType.Length; i++)
        {
            // 1. Visualizza la porzione di testo fino al carattere corrente
            introText.text = textToType.Substring(0, i);

            // 2. Controlla se il carattere appena aggiunto è un newline (\n)
            if (i < textToType.Length && textToType[i] == '\n')
            {
                continue;
            }

            // 3. Aspetta il tempo di scrittura solo per i caratteri visibili
            yield return new WaitForSeconds(typingSpeed);
        }
        scritte.SetActive(false);
    }

    // Coroutine che gestisce la dissolvenza (Fade)
    IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            introText.alpha = newAlpha;

            yield return null; // Aspetta il frame successivo
        }

        // Assicura che l'alpha finale sia raggiunto con precisione
        introText.alpha = endAlpha;
        sfondotesto.SetActive(false);
        boxtesto.SetActive(true);
        testo01.SetActive(true);
        scriptMovimentoDaDisattivare.enabled = true;
    }
    
}