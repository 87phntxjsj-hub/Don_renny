using UnityEngine;
using System.Collections;
using TMPro; // **IMPORTANTE: Serve per usare TextMeshPro**

public class TextFader : MonoBehaviour
{
    // Tempo in secondi necessario per completare l'effetto di svanimento
    public float fadeDuration = 2f; 
    
    // Riferimento al componente TextMeshPro
    private TMP_Text textComponent;
    
    // Variabile per tracciare se il fade è già in corso
    private bool isFading = false;

    void Start()
    {
        // Tenta di ottenere il componente TextMeshPro
        textComponent = GetComponent<TMP_Text>();
        
        
    }
    
    // Aggiornamento per l'input (come nell'esempio precedente)
    public void Update()
    {
        // Avvia il fade solo quando si preme (GetKeyDown) e se non è già in corso
        if (Input.GetKeyDown(KeyCode.Space) && textComponent != null && !isFading)
        {
            StartFadeOut();
        }
    }

    // Funzione pubblica per avviare il processo di svanimento
    public void StartFadeOut()
    {
        StopAllCoroutines(); // Ferma ogni coroutine precedente
        StartCoroutine(FadeOutCoroutine());
    }

    // Coroutine che gestisce l'animazione di svanimento
    IEnumerator FadeOutCoroutine()
    {
        isFading = true; 
        float currentTime = 0f;
        
        // Legge il colore di partenza (compreso l'alpha attuale)
        Color startColor = textComponent.color;
        
        while (currentTime < fadeDuration)
        {
            currentTime += Time.deltaTime;
            float t = currentTime / fadeDuration;
            
            // L'Alpha interpolato va dall'alpha iniziale (startColor.a) a 0f
            float newAlpha = Mathf.Lerp(startColor.a, 0f, t);

            // Crea un nuovo colore con l'alpha aggiornato
            Color newColor = new Color(startColor.r, startColor.g, startColor.b, newAlpha);

            // Assegna il nuovo colore al componente di testo
            textComponent.color = newColor;

            yield return null;
        }

        // Dopo lo svanimento completo, assicura che l'alpha sia 0 
        Color finalColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
        textComponent.color = finalColor;

        isFading = false;
        gameObject.SetActive(false);
        }
}