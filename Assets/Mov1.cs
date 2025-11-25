using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mov1 : MonoBehaviour
{
    float v;
    float h;

    float kecepatan = 5f;
    float kecputaran = 4f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(new Vector3(0, 0, v) * kecepatan * Time.deltaTime);
        this.transform.Rotate(new Vector3(0,h, 0)* kecputaran * Time.deltaTime);
    }
}
