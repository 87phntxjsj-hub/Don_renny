using UnityEngine;

public class avviamulino : MonoBehaviour


{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject dialogo;
    public GameObject don;
    public GameObject pancia;
    public GameObject audiomappa1;
    public GameObject pancia2;
    public string stringa = "input_movimenti";
    public string parameterName = "movimenti";
    public string guarda = "guarda_giu";
    private MonoBehaviour scriptMovimentoDaDisattivare;
    private Animator animazione;
    
    void Start()
    {
        scriptMovimentoDaDisattivare = don.GetComponent(stringa) as MonoBehaviour; 
       animazione = don.GetComponent<Animator>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        dialogo.SetActive(true);
        scriptMovimentoDaDisattivare.enabled = false;
        gameObject.SetActive(false);
        animazione.SetInteger(parameterName, 0);
        animazione.SetBool(guarda, false);
        pancia.SetActive(false);
        pancia2.SetActive(true);
        audiomappa1.SetActive(false);
        
    }
    
}
