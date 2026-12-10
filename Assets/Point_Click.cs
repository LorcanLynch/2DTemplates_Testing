using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;

public class Point_Click : MonoBehaviour
{
    Vector2 mousePos;
    Vector2 target;

    Animator anim; 
    // Start is called before the first frame update
    void Start()
    {
        target = transform.position;
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mousePos = Input.mousePosition;
            target = Camera.main.ScreenToWorldPoint(mousePos);
            anim.SetBool("moving", true);
        }
       
            transform.position = Vector2.MoveTowards(transform.position, target, 1f * Time.deltaTime);

        if (transform.position.x == target.x && transform.position.y == target.y)
        {
            anim.SetBool("moving", false);
        }

    }


   


}
