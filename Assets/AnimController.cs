using System.Collections;
using System.Collections.Generic;
using System.Runtime;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class AnimController : MonoBehaviour
{
    Rigidbody2D rb;
    float moveSpeed = 10.0f;
    
    bool grounded = true;
    public LayerMask groundLayer;

    Animator anim;

    Vector2 targetVelocity = Vector2.zero;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
       
    // Update is called once per frame
    void Update()
    {
     
        if(Input.GetKey(KeyCode.A))
        {
            
            targetVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
            transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
        }
        else if (Input.GetKey(KeyCode.D))
        {

            targetVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
            transform.rotation = quaternion.identity;
        }
        else
        {
            targetVelocity = Vector2.zero + new Vector2(0, rb.linearVelocity.y);  
        }

       rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, .5f);
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.linearVelocity += new Vector2(0, 5);
            anim.SetTrigger("Jump");
        }
        anim.SetFloat("MoveSpeed",Mathf.Abs(rb.linearVelocity.x));

        if(Input.GetKeyDown(KeyCode.Q))
        {
            anim.SetTrigger("Attack");
        }


        RaycastHit2D ray;
        
        ray = Physics2D.Raycast(gameObject.transform.position, Vector2.down, 1f,groundLayer);
        
        if(ray )
        {
            grounded = true;
            anim.SetBool("Grounded", true);
            
        }
        else
        {
            grounded = false;
            anim.SetBool("Grounded", false);
        }
    }
}
