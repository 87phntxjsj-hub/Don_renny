using UnityEngine;

public class attivazioneleva : MonoBehaviour

{

    public GameObject dialogo01leva;
    public GameObject buio;
    public GameObject leva_giu;
    public GameObject esci;
    public GameObject leva_su;
    public GameObject don;
    private Animator animazione;
    public string parameterName = "movimenti";
    public string guarda = "guarda_giu";
    
    public string script = "input_movimenti";

    private MonoBehaviour scriptMovimentoDaDisattivare;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scriptMovimentoDaDisattivare = don.GetComponent(script) as MonoBehaviour;
        animazione = don.GetComponent<Animator>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D other)
    {
        buio.SetActive(false);
        leva_giu.SetActive(false);
        leva_su.SetActive(true);
        dialogo01leva.SetActive(true);
        esci.SetActive(true);
        scriptMovimentoDaDisattivare.enabled = false;
        AttivaAnimazione();
        gameObject.SetActive(false);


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
