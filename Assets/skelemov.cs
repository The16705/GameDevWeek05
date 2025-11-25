using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skelemov : MonoBehaviour
{
    GameObject movepoint;
    List<GameObject> listPoint = new List<GameObject>();
    float speedMove = 2f;
    GameObject hero;
    Animator anim;

    int curr = 0;

    void Start()
    {
        anim = GetComponent<Animator>();
        hero = GameObject.Find("Lady Pirate");
        movepoint = GameObject.Find("movepoint");

        foreach (Transform child in movepoint.transform)
        {
            listPoint.Add(child.gameObject);
        }
    }

    void Update()
    {
        if (listPoint.Count == 0) return;

        if (Vector3.Distance(hero.transform.position, transform.position) < 2f)
        {
            anim.SetBool("isjalan", true);

            Vector3 targetPos = new Vector3(hero.transform.position.x, transform.position.y, hero.transform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speedMove * Time.deltaTime);

            Vector3 direction = targetPos - transform.position;
            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }

            if (Vector3.Distance(hero.transform.position, transform.position) < 0.8f && !anim.GetBool("isserang"))
            {
                anim.SetBool("isserang", true);
            }
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        anim.SetBool("isjalan", true);

        Vector3 targetPos = new Vector3(listPoint[curr].transform.position.x,
                                        transform.position.y,
                                        listPoint[curr].transform.position.z);

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speedMove * Time.deltaTime);

        Vector3 direction = targetPos - transform.position;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        Vector3 posMusuh = new Vector3(transform.position.x, listPoint[curr].transform.position.y, transform.position.z);
        if (Vector3.Distance(listPoint[curr].transform.position, posMusuh) < 0.1f)
        {
            curr++;
            if (curr >= listPoint.Count)
            {
                curr = 0;
            }
        }
    }

    void DealDamage()
    {
        if (hero == null) return;

        if (Vector3.Distance(hero.transform.position, transform.position) < 1.5f)
        {
            Animator heroAnim = hero.GetComponent<Animator>();
            heroAnim.SetBool("hitted", true);
            Debug.Log("Hero got hit by skeleton!");
        }
    }

    void resetserang()
    {
        anim.SetBool("isserang", false);
        Debug.Log("Attack animation ended");
    }
}
