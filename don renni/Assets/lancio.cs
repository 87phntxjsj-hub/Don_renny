using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class lancio : MonoBehaviour
{
    public GameObject suono;
    public GameObject don;
    public GameObject testofinale;
    public string volaree = "volo";
    private Animator animazione;
    public Transform don2;
    public Vector3 posizioneTarget = new Vector3(0.0f,-67.0f, 1.0f); 
    public float durataMovimento = 2.0f;
    public string stringa = "input_movimenti";
    public string guarda = "guarda_giu";
    public GameObject vento;

    public GameObject nuvola1;
    public GameObject nuvola2;
    public GameObject nuvola3;
    public GameObject nuvola4;
    public GameObject nuvola5;
    public GameObject nuvola6;
    public GameObject nuvola7;
    public GameObject nuvola8;
    public GameObject nuvola9;
    public GameObject nuvola10;
    public GameObject nuvola11;
    public GameObject nuvola12;
    public GameObject nuvola13;
    public GameObject nuvola14;
    public GameObject nuvola15;
    public string parameterName = "movimenti";

    private MonoBehaviour scriptMovimentoDaDisattivare;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scriptMovimentoDaDisattivare = don.GetComponent(stringa) as MonoBehaviour; 
        animazione = don.GetComponent<Animator>();

    }
    
    IEnumerator SpostaOggetto(Vector3 target, float durata)
    {
        float tempoTrascorso = 0;
        // Salva la posizione INIZIALE dell'OGGETTO DA SPOSTARE
        Vector3 posizioneIniziale = don2.position;

        while (tempoTrascorso < durata)
        {
            float frazione = tempoTrascorso / durata;

            // Applica la posizione interpolata all'OGGETTO DA SPOSTARE
            don2.position = Vector3.Lerp(posizioneIniziale, target, frazione);

            tempoTrascorso += Time.deltaTime;
            yield return null;
        }
    }
    // Update is called once per frame
    IEnumerator vola()
    {
        scriptMovimentoDaDisattivare.enabled = false;
        animazione.SetBool(guarda, true);
        animazione.SetInteger(parameterName, 0);
        vento.SetActive(false);
        yield return new WaitForSeconds(4);
        suono.SetActive(true);
        yield return new WaitForSeconds(6);
        StartCoroutine(SpostaOggetto(posizioneTarget, durataMovimento));
        testofinale.SetActive(true);
        animazione.SetBool(volaree, true);
        nuvola1.SetActive(true);
        nuvola2.SetActive(true);
        nuvola3.SetActive(true);
        nuvola4.SetActive(true);
        nuvola5.SetActive(true);
        nuvola6.SetActive(true);
        nuvola7.SetActive(true);
        nuvola8.SetActive(true);
        nuvola9.SetActive(true);
        nuvola10.SetActive(true);
        nuvola11.SetActive(true);
        nuvola12.SetActive(true);
        nuvola13.SetActive(true);
        nuvola14.SetActive(true);
        nuvola15.SetActive(true);


    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(vola());
    }
}
