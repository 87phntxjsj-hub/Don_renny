using UnityEngine;

public class esci : MonoBehaviour


{
    public Transform box;
    
    public GameObject audiolibreria;
    public GameObject audiomappa1;
    
    public GameObject pavimantobiblioteca;
    public GameObject camino;
    public GameObject libreria1;
    public GameObject avviadialogo;
    public GameObject libreria2;
    public GameObject libreria3;
    public GameObject libreria4;
    public GameObject ragnatela1;
    public GameObject ragnatela2;
    public GameObject ragnatela3;
    public GameObject ragnatela4;
    public GameObject muro1;
    public GameObject muro2;
    public GameObject muro3;
    public GameObject puntoe;
    public GameObject leva;
    public GameObject fuoribiblioteca;
    public GameObject limite01;
    public GameObject limite02;
    public GameObject limite03;
    public GameObject limite04;
    public GameObject isolavolante;
    public GameObject avvialeva;
    public Camera mainCam;
    public float newCameraSize = 8f;
    public float zoomSpeed = 5f;

    public GameObject mappa;
    public GameObject cielo;
    public GameObject albero1;
    public GameObject albero2;
    public GameObject albero3;
    public GameObject albero4;
    public GameObject albero5;
    public GameObject albero6;

    public GameObject biblioteca;

    public GameObject sasso1;
    public GameObject sasso2;
    public GameObject navi;
    public GameObject barile1;
    public GameObject barile2;
    public GameObject barile3;
    public GameObject barile4;
    public GameObject laghetto;

    public GameObject mulino;

    public GameObject nuvola1;
    public GameObject nuvola2;
    public GameObject nuvola3;
    
    bool uscito;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCam = Camera.main;
        
        // Update is called once per frame
    }
    void Update()
    {
        if (uscito == true)
        {
            mainCam.orthographicSize = Mathf.Lerp(
            mainCam.orthographicSize,
            newCameraSize,
            Time.deltaTime * zoomSpeed);
            
        }

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        pavimantobiblioteca.SetActive(false);
        camino.SetActive(false);
        avviadialogo.SetActive(false);
        avvialeva.SetActive(false);
        libreria1.SetActive(false);
        libreria2.SetActive(false);
        libreria3.SetActive(false);
        libreria4.SetActive(false);
        ragnatela1.SetActive(false);
        ragnatela2.SetActive(false);
        ragnatela3.SetActive(false);
        ragnatela4.SetActive(false);
        limite01.SetActive(false);
        limite02.SetActive(false);
        limite03.SetActive(false);
        limite04.SetActive(false);
        muro1.SetActive(false);
        muro2.SetActive(false);
        muro3.SetActive(false);
        puntoe.SetActive(false);
        fuoribiblioteca.SetActive(false);
        leva.SetActive(false);
        mappa.SetActive(true);
        cielo.SetActive(true);
        isolavolante.SetActive(true);
        albero1.SetActive(true);
        albero2.SetActive(true);
        albero3.SetActive(true);
        albero4.SetActive(true);
        albero5.SetActive(true);
        albero6.SetActive(true);
        biblioteca.SetActive(true);
        sasso1.SetActive(true);
        sasso2.SetActive(true);
        navi.SetActive(true);
        barile1.SetActive(true);
        barile2.SetActive(true);
        barile3.SetActive(true);
        barile4.SetActive(true);
        mulino.SetActive(true);
        laghetto.SetActive(true);
        nuvola1.SetActive(true);
        nuvola2.SetActive(true);
        nuvola3.SetActive(true);
        audiolibreria.SetActive(false);
        Vector3 nuovascala = new Vector3(1.3f, 1.3f, 1.3f);
        Vector3 nuovaposizione = new Vector3(0f, -7.2f, 0);
        if (uscito == false)
        {
            audiomappa1.SetActive(true);
            box.localScale = nuovascala;
            box.position = nuovaposizione;
        }
        
        
        
        mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, newCameraSize, Time.deltaTime * zoomSpeed);
        uscito = true;
        
    }

}
