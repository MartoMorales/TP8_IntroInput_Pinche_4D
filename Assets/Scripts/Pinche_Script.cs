using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pinche_Script : MonoBehaviour
{
    public float rotationSpeed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)){
            rotationSpeed = 2f;
        } else if(Input.GetKeyUp(KeyCode.Space))
        {
            rotationSpeed = 0f;
        }
        

        transform.Rotate(0,0,rotationSpeed);    
    }
}
