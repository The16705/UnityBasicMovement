using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hero : MonoBehaviour
{
    GameObject cam;
    public float kec = 4f;
    float v;
    float h;
    public float turnSpeed = 1f;
    public float jumpForce = 2f;

    bool onGround = true;

    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        cam = GameObject.Find("Main Camera");
        rb = this.GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {
        v = Input.GetAxis("Vertical");
        h = Input.GetAxis("Horizontal");
        this.transform.rotation = cam.transform.rotation;

        if (Input.GetKeyDown(KeyCode.Space) && onGround)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            onGround = false;
        }

        if (v != 0 || h != 0)
        {
            if (h != 0)
            {
                this.transform.Translate(new Vector3(h, 0, 0) * Time.deltaTime * kec, Space.Self);
            }
            this.transform.Translate(new Vector3(0, 0, v) * Time.deltaTime * kec, Space.Self);

        }


    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Tanah"))
        {
            onGround = true;
        }
    }
}
