using UnityEngine;

public class CollisionTrigger : MonoBehaviour
{
    [Tooltip("Trascina qui il GameObject da attivare (il target)")]
    public GameObject dialogocheparte;
    private float startY;
    public GameObject don;
    public string parameterName = "movimenti";
    public string guarda = "guarda_giu";
    private Animator animazione;
    [Tooltip("GameObject che contiene lo script da disattivare (es. il Player)")]
    public GameObject disattivazioneoggetto;
    
    // Assicurati che il nome di questo script sia corretto: es. "Input_movimenti"
    public string scriptdadisattivare = "Input_movimenti";
    
    // Riferimento al componente script che vogliamo disattivare
    private MonoBehaviour scriptMovimentoDaDisattivare; // Rinominato per chiarezza
    
    public GameObject box_testo;
    
    [Tooltip("Inserisci il Tag dell'oggetto che deve colpire (es. 'Player')")]
    public string requiredTag = "Player";

    void Start()
    {
        startY = transform.position.y;
        if (disattivazioneoggetto != null)
        {
            // Tenta di ottenere il componente script
            scriptMovimentoDaDisattivare = disattivazioneoggetto.GetComponent(scriptdadisattivare) as MonoBehaviour;


        }
        if (don != null)
        {
            // Ottiene il componente Animator dall'oggetto target
            animazione = don.GetComponent<Animator>();

            
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Controlla il Tag
        if (other.CompareTag(requiredTag))
        {
            // --- Logica di Attivazione ---
            if (dialogocheparte != null && dialogocheparte.activeSelf == false)
            {
                dialogocheparte.SetActive(true);
                if (box_testo != null)
                {
                    box_testo.SetActive(true);
                }

                // 🛑 CHIAMATA: Disattiva lo script di movimento del Player
                DisableTargetScript();
                AttivaAnimazione();
            }

            // 2. 💥 AUTODISATTIVA L'OGGETTO CORRENTE
            gameObject.SetActive(false);
        }
    }

    public void DisableTargetScript()
    {
        // ✅ CONTROLLO DI SICUREZZA: Esegue l'azione SOLO SE lo script è stato trovato (non è null)
        if (scriptMovimentoDaDisattivare != null)
        {
            scriptMovimentoDaDisattivare.enabled = false;

        }
        else
        {

        }
    }
    public void AttivaAnimazione()
    {
        if (don != null)
        {
            // Esempio: imposta un parametro Booleano su 'true'
            animazione.SetInteger(parameterName, 0);
            animazione.SetBool(guarda, false);
            
        }
    }
}