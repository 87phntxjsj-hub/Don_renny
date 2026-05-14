using UnityEditor.Build.Content;
using UnityEngine;

public class vaivia : MonoBehaviour
{
    public GameObject intro;
    public GameObject videoplayer;
    public GameObject raw;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            intro.SetActive(true);
            videoplayer.SetActive(false);
            raw.SetActive(false);

        }
    }
}
