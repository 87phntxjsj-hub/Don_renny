using UnityEngine;
using System.Collections;

public class Fader : MonoBehaviour
{
    // Durata della dissolvenza in secondi
    public float fadeDuration = 1.0f;

    // Riferimento al componente Renderer dell'oggetto
    private Renderer rend;

    void Start()
    {
        // Ottiene il componente Renderer all'avvio
        rend = GetComponent<Renderer>();

        // Assicurati che il materiale sia nel modo corretto per la dissolvenza
        // (es. "Fade" o "Transparent")
        if (rend.material.GetTag("RenderType", false) != "Transparent" && rend.material.GetTag("RenderType", false) != "Fade")
        {
            Debug.LogWarning("Il materiale di " + gameObject.name + " non è impostato su 'Fade' o 'Transparent'. Potrebbe non funzionare.");
        }
    }

    /// <summary>
    /// Avvia la dissolvenza per far scomparire l'oggetto (fade out).
    /// </summary>
    public void FadeOut()
    {
        StartCoroutine(FadeCoroutine(0f)); // Alpha target 0 (invisibile)
    }

    /// <summary>
    /// Avvia la dissolvenza per far comparire l'oggetto (fade in).
    /// </summary>
    public void FadeIn()
    {
        StartCoroutine(FadeCoroutine(1f)); // Alpha target 1 (completamente visibile)
    }

    // Coroutine per eseguire la dissolvenza nel tempo
    private IEnumerator FadeCoroutine(float targetAlpha)
    {
        // Ottiene il colore iniziale
        Color startColor = rend.material.color;
        
        // Ottiene il colore target
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, targetAlpha);

        // Tempo trascorso
        float time = 0;

        // Esegue il loop finché il tempo non supera la durata
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            
            // Calcola il progresso (da 0 a 1)
            float progress = time / fadeDuration;
            
            // Interpola linearmente il colore
            Color newColor = Color.Lerp(startColor, targetColor, progress);
            
            // Assegna il nuovo colore (modificando l'Alpha)
            rend.material.color = newColor;

            // Aspetta il prossimo frame
            yield return null;
        }

        // Assicura che l'Alpha finale sia impostato correttamente
        rend.material.color = targetColor;

        // Puoi disattivare l'oggetto alla fine di un FadeOut se vuoi che sparisca completamente
        if (targetAlpha == 0f)
        {
            // Esempio: gameObject.SetActive(false);
        }
    }
}