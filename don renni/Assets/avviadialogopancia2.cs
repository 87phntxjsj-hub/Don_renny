using UnityEditor.Build.Content;
using UnityEngine;

public class avviadialogopancia2 : MonoBehaviour
{
    public GameObject testobancia2;
    public GameObject box_testo;
    public GameObject don;
    public string stringa = "input_movimenti";
    public string parameterName = "movimenti";
    public string guarda = "guarda_giu";
    private MonoBehaviour scriptMovimentoDaDisattivare;
    private Animator animazione;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       scriptMovimentoDaDisattivare = don.GetComponent(stringa) as MonoBehaviour; 
       animazione = don.GetComponent<Animator>();
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D collision)
    {
        testobancia2.SetActive(true);
        box_testo.SetActive(true);
        gameObject.SetActive(false);
        animazione.SetInteger(parameterName, 0);
        animazione.SetBool(guarda, true);
        scriptMovimentoDaDisattivare.enabled = false;
    }
}
