using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class herosc : MonoBehaviour
{
    Animator anim;
    float comboAtk = 0f;
    float lastAtk = 0;
    GameObject cam;
    float kec = 2f;
    float v;
    float h;
    public float turnSpeed = 1f;
    // Start is called before the first frame update
    void Start()
    {
        anim = this.GetComponent<Animator>();
        cam = GameObject.Find("Main Camera");
        
    }

    // Update is called once per frame
    void Update()
    {
        v = Input.GetAxis("Vertical");
        h = Input.GetAxis("Horizontal");
        this.transform.rotation = cam.transform.rotation;
        if(v != 0 || h != 0){
            anim.SetBool("jalan", true);
            if( h != 0){
                this.transform.Translate(new Vector3(h,0,0) * Time.deltaTime * kec, Space.Self);
            }
            this.transform.Translate(new Vector3(0,0,v) * Time.deltaTime * kec, Space.Self);
        }else{
            anim.SetBool("jalan",false);
        }
        if(Input.GetKeyDown(KeyCode.Space)){
            anim.SetBool("lompat",true);
        }

        //atk
        if(Input.GetButtonDown("Fire1")){
            lastAtk = Time.time;
            comboAtk ++;
            comboAtk = Mathf.Clamp(comboAtk, 0, 3);
            this.GetComponent<Animator>().SetFloat("serang", comboAtk);
        }

        //reset atk
        if(Time.time - lastAtk >= 1f){
            comboAtk = 0;
            this.GetComponent<Animator>().SetFloat("serang",comboAtk);
        }
    }
    public void reset_lompat() {
    anim.SetBool("lompat", false);
    }


    void resethit(){
        anim.SetBool("hitted",false);
    }
}
