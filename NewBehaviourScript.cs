using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    Rigidbody rb;
    
    static int score = 0;
    static int ground = 0;

    void Start(){
        rb = GetComponent<Rigidbody>();
         rb.mass = 1000;
    }
    
    
    void OnCollisionEnter(Collision col){
        if(col.gameObject.tag == "green"){
            rb.AddForce(0, 0 , 100f);
        }
        if(col.gameObject.tag == "ground"){
            ground = ground + 1; 
            Destroy(gameObject);
        }
        if(ground >= 6){
            Debug.Log("lose");
        }
        
      
    }
    void OnMouseDown(){
        score = score + 1;
        Debug.Log("счет:" + score);
        Destroy(gameObject);
      if(score >= 6){
            Debug.Log("win");
        }
       
    }
}
