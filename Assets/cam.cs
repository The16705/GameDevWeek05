using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cam : MonoBehaviour
{
    GameObject hero;
    // Start is called before the first frame update
    void Start()
    {
        hero = GameObject.Find("Lady Pirate");
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 poscam = hero.transform.localPosition;
        poscam -= this.transform.forward * 5f;
        this.transform.position = poscam; 
        mousemove();
    }

    void mousemove(){
            this.transform.RotateAround(hero.transform.position, Vector3.up, Input.GetAxis("Mouse X") * 4f);
        if(this.transform.localEulerAngles.x > 0 && this.transform.localEulerAngles.x < 50){
            this.transform.RotateAround(hero.transform.position, Vector3.left, Input.GetAxis("Mouse Y") * 4f);
        }else if(this.transform.localEulerAngles.x > 340){
            this.transform.RotateAround(hero.transform.position, Vector3.left, -0.1f);
        }else if(this.transform.localEulerAngles.x > 50){
            this.transform.RotateAround(hero.transform.position, Vector3.left, 0.1f);
        }
        transform.LookAt(hero.transform);
    }
}
