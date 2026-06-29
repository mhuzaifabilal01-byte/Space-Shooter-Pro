using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Laser : MonoBehaviour
{
    private float speed = 8.0f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        FireLaser();
    }
     void FireLaser()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        if (transform.position.y >= 8f)
        {
            if(transform.parent!=null)
            {
                Destroy(transform.parent.gameObject);   
            }
            Destroy(this.gameObject);
        }
    }
}
