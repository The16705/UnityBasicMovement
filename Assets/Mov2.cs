using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mov2 : MonoBehaviour
{
    float h;
    float v;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        this.transform.rotation = Quaternion.LookRotation(new Vector3(h, 0, v));
        this.transform.Translate(this.transform.forward * v * Time.deltaTime);
        this.transform.Translate(this.transform.right * -h * Time.deltaTime);
    }
}
