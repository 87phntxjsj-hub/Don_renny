using UnityEngine;

public class avviapancia1_1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject dialogo;
    public GameObject box_testo;
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D collision)
    {
        dialogo.SetActive(true);
        box_testo.SetActive(true);
        gameObject.SetActive(false);
    }
}
