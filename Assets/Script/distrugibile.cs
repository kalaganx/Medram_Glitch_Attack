using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class distrugibile : MonoBehaviour
{
    // Start is called before the first frame update
    public int vita;
    public GameObject ogg;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void  colpito()
    {
        vita=vita-1;
        if (vita <= 0)
        {
           morte();
        }
    }

    public void  morte()
    {
        Destroy(ogg);
    }
}
