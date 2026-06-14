using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scheletro : distrugibile
{
    Animator skeletonAnimator;
    private bool clickato= false;//evita bug
    public GameObject schelletro;

    // Start is called before the first frame update
    void Start()
    {
        skeletonAnimator = ogg.GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // serve per resuscitare lo scheletro ma va assegnato a iltasto play
    public void  resuscita()
    {
        if (clickato == false)
        {
            if (Random.Range(1, 3) > 1)
            {
                Debug.Log("VIVO");
                vita = 1;
                skeletonAnimator.SetTrigger("Alive");
                Invoke("body", 1.5f);
            }
            else
            {
                vita = 0;
                Destroy(ogg.GetComponent<Rigidbody2D>());
                ogg.GetComponent<BoxCollider2D>().enabled = false;
            }
            clickato = true;
        }
    }
    public void body()
    {
        schelletro.SetActive(true);
        ogg.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void m()
    {
        Debug.Log("morto");
    }
}
