using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] Transform[] point;  
    int idxPoint = 0;
    public float kec = 3f;              
    public bool lihatHero = false;     
    GameObject hero;

    public float waitTime = 5f;  
    private float waitCounter = 0f;
    private bool isWaiting = false;

    // Start is called before the first frame update
    void Start()
    {
        hero = GameObject.Find("Hero");
    }

    // Update is called once per frame
    void Update()
    {
        if (lihatHero)
        {
            ChaseHero();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (isWaiting)
        {
            waitCounter -= Time.deltaTime;
            if (waitCounter <= 0f)
            {
                isWaiting = false;
                idxPoint = 0;
            }
            return;
        }

        Vector3 posTarget = new Vector3(point[idxPoint].position.x, this.transform.position.y, point[idxPoint].position.z);
        this.transform.position = Vector3.MoveTowards(this.transform.position, posTarget, kec * Time.deltaTime);

        Vector3 posPutaranTarget = posTarget - this.transform.position;
        this.transform.rotation = Quaternion.LookRotation(posPutaranTarget, Vector3.up);

        Vector3 posMusuh = new Vector3(this.transform.position.x, point[idxPoint].position.y, this.transform.position.z);
        if (Vector3.Distance(posMusuh, point[idxPoint].position) < 0.1f)
        {
            idxPoint++;
            if (idxPoint >= point.Length)
            {
                idxPoint = point.Length - 1;
                isWaiting = true;
                waitCounter = waitTime;
            }
        }
    }

    void ChaseHero()
    {
        Vector3 posTarget = hero.transform.position;
        Vector3 posPutaranTarget = posTarget - this.transform.position;

        this.transform.rotation = Quaternion.LookRotation(posPutaranTarget, Vector3.up);
        this.transform.position = Vector3.MoveTowards(this.transform.position, posTarget, kec * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Hero"))
        {
            lihatHero = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Hero"))
        {
            lihatHero = false;
        }
    }
}
