using UnityEngine;

public class input_movimenti : MonoBehaviour

{
    Animator animator;
    private Rigidbody2D rb;
    
    public float velocita = 5f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
        animator.SetBool("guarda_giu", false);
    }
    void Update()
    {
        
        if (Input.GetKey(KeyCode.S))
        {
            transform.position += Vector3.down * velocita * Time.deltaTime;
            animator.SetInteger("movimenti", 1);
            animator.SetBool("guarda_giu", true);

        }
        else if (Input.GetKey(KeyCode.W))
        {
            transform.position += Vector3.up * velocita * Time.deltaTime;
            animator.SetInteger("movimenti", 2);
            animator.SetBool("guarda_giu", false);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * velocita * Time.deltaTime;
            animator.SetInteger("movimenti", 3);
            animator.SetBool("guarda_giu", true);
        }
        else if(Input.GetKey(KeyCode.A))
        {
            transform.position += Vector3.left * velocita * Time.deltaTime;
            animator.SetInteger("movimenti", 4);
            animator.SetBool("guarda_giu", true);
        }
        else
        {
            
            
            animator.SetInteger("movimenti", 0);  
            
            

        }
    }
}
